using FluentAssertions;
using Moq;
using TiendaApi.Application.Features.Sales;
using TiendaApi.Application.Features.Sales.Request;
using TiendaApi.Domain.Entities;
using TiendaApi.Domain.Enums;
using TiendaApi.Domain.Exceptions;
using TiendaApi.UnitTests.Helpers;

namespace TiendaApi.UnitTests.Application;

public class SaleServiceTests
{
    private readonly MockUnitOfWork _mockUow;
    private readonly SaleService _saleService;

    public SaleServiceTests()
    {
        _mockUow = new MockUnitOfWork();
        _saleService = new SaleService(_mockUow.Object);
    }

    private static Product CreateActiveProduct(int stock = 10, decimal salePrice = 5.00m)
    {
        return Product.Create(
            name: "Producto Test",
            sku: "TST-001",
            purchasePrice: 2.00m,
            salePrice: salePrice,
            stock: stock,
            minStock: 5,
            categoryId: Guid.NewGuid());
    }

    private static Customer CreateActiveCustomer(decimal creditLimit = 500)
    {
        return Customer.Create("Cliente Test", null, null, creditLimit);
    }

    private static CashRegister CreateCashRegister(Guid userId)
    {
        return CashRegister.Create(userId, 0, "Apertura de caja");
    }

    private static CreateSaleRequest CreateRequest(
        SalePaymentType paymentType = SalePaymentType.Efectivo,
        Guid? customerId = null,
        Guid? productId = null,
        int quantity = 2)
    {
        return new CreateSaleRequest(
            paymentType,
            customerId,
            [new SaleItemRequest(productId ?? Guid.NewGuid(), quantity)]
        );
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldCreateSale()
    {
        var product = CreateActiveProduct(stock: 10);
        var productId = product.Id;
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);
        var cashRegisterId = cashRegister.Id;
        var request = CreateRequest(productId: productId, quantity: 2);

        _mockUow.Products.Setup(r => r.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.CashRegisters.Setup(u => u.GetOpenByUserAsync(userId)).ReturnsAsync(cashRegister);
        _mockUow.Sales.Setup(r => r.GetWithDetailsAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Guid id) => Sale.Create(userId, request.PaymentType, cashRegisterId, request.CustomerId));
        _mockUow.Alerts.Setup(r => r.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Alert, bool>>>())).ReturnsAsync(false);

        var action = async () => await _saleService.CreateAsync(request, userId);

        await action.Should().NotThrowAsync();
        product.Stock.Should().Be(8);
        _mockUow.Sales.Verify(r => r.AddAsync(It.IsAny<Sale>()), Times.Once);
        _mockUow.Mock.Verify(u => u.SaveChangesAsync(), Times.AtLeastOnce);
    }

    [Fact]
    public async Task CreateAsync_WithInsufficientStock_ShouldThrow()
    {
        var product = CreateActiveProduct(stock: 1);
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);

        _mockUow.Products.Setup(u => u.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.CashRegisters.Setup(u => u.GetOpenByUserAsync(userId)).ReturnsAsync(cashRegister);

        var request = CreateRequest(productId: product.Id, quantity: 5);
        var action = async () => await _saleService.CreateAsync(request, userId);

        await action.Should().ThrowAsync<InsufficientStockException>();
    }

    [Fact]
    public async Task CreateAsync_WithNonExistentProduct_ShouldThrow()
    {
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);

        _mockUow.Products.Setup(u => u.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([]);
        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.CashRegisters.Setup(u => u.GetOpenByUserAsync(userId)).ReturnsAsync(cashRegister);

        var request = CreateRequest();
        var action = async () => await _saleService.CreateAsync(request, userId);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithFiado_ShouldUpdateCustomerDebt()
    {
        var product = CreateActiveProduct(stock: 10, salePrice: 5.00m);
        var customer = CreateActiveCustomer(creditLimit: 500);
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);

        _mockUow.Products.Setup(u => u.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        _mockUow.Customers.Setup(u => u.GetByIdAsync(customer.Id)).ReturnsAsync(customer);
        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());

        var saleSimulada = Sale.Create(userId, SalePaymentType.Fiado, cashRegisterId: cashRegister.Id, customerId: customer.Id);
        saleSimulada.AddDetails([(product.Id, 2, 5.00m)]);

        _mockUow.CashRegisters.Setup(u => u.GetOpenByUserAsync(userId)).ReturnsAsync(cashRegister);
        _mockUow.Sales.Setup(u => u.GetWithDetailsAsync(It.IsAny<Guid>())).ReturnsAsync(saleSimulada);
        _mockUow.Alerts.Setup(r => r.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Alert, bool>>>())).ReturnsAsync(false);

        var request = new CreateSaleRequest(SalePaymentType.Fiado, customer.Id, [new SaleItemRequest(product.Id, 2)]);
        await _saleService.CreateAsync(request, userId);

        customer.HasDebt().Should().BeTrue();
        customer.CurrentDebt.Should().Be(10);
    }

    [Fact]
    public async Task CreateAsync_WithFiadoAndNoCustomer_ShouldThrow()
    {
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);

        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.CashRegisters.Setup(u => u.GetOpenByUserAsync(userId)).ReturnsAsync(cashRegister);

        var request = CreateRequest(paymentType: SalePaymentType.Fiado, customerId: null);
        var action = async () => await _saleService.CreateAsync(request, userId);

        await action.Should().ThrowAsync<DomainException>().WithMessage("*cliente*obligatorio*");
    }

    [Fact]
    public async Task CreateAsync_WithInactiveCustomer_ShouldThrow()
    {
        var customer = CreateActiveCustomer();
        customer.Deactivate();
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);
        var product = CreateActiveProduct(stock: 10);

        _mockUow.Customers.Setup(r => r.GetByIdAsync(customer.Id)).ReturnsAsync(customer);
        _mockUow.Products.Setup(r => r.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.CashRegisters.Setup(u => u.GetOpenByUserAsync(userId)).ReturnsAsync(cashRegister);

        var request = new CreateSaleRequest(SalePaymentType.Fiado, customer.Id, [new SaleItemRequest(product.Id, 2)]);
        var action = async () => await _saleService.CreateAsync(request, userId);

        await action.Should().ThrowAsync<DomainException>().WithMessage("*inactivo*");
    }

    [Fact]
    public async Task CancelAsync_ShouldRestoreStock()
    {
        var product = CreateActiveProduct(stock: 8);
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);
        var sale = Sale.Create(userId, SalePaymentType.Efectivo, cashRegisterId: cashRegister.Id);
        sale.AddDetails([(product.Id, 2, 5.00m)]);

        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.Sales.Setup(r => r.GetWithDetailsAsync(sale.Id)).ReturnsAsync(sale);
        _mockUow.Products.Setup(r => r.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);

        await _saleService.CancelAsync(sale.Id, userId);

        product.Stock.Should().Be(10);
        sale.Status.Should().Be(SaleStatus.Cancelada);
    }

    [Fact]
    public async Task CancelAsync_WithFiado_ShouldRevertCustomerDebt()
    {
        var product = CreateActiveProduct(stock: 8);
        var customer = CreateActiveCustomer();
        var userId = Guid.NewGuid();
        var cashRegister = CreateCashRegister(userId);
        customer.AddDebt(10.00m);

        var sale = Sale.Create(userId, SalePaymentType.Fiado, cashRegister.Id, customer.Id);
        sale.AddDetails([(product.Id, 2, 5.00m)]);

        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.Sales.Setup(r => r.GetWithDetailsAsync(sale.Id)).ReturnsAsync(sale);
        _mockUow.Products.Setup(r => r.GetByIdsAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        _mockUow.Customers.Setup(r => r.GetByIdAsync(customer.Id)).ReturnsAsync(customer);

        await _saleService.CancelAsync(sale.Id, userId);

        customer.CurrentDebt.Should().Be(0);
        customer.HasDebt().Should().BeFalse();
    }

    [Fact]
    public async Task CancelAsync_AlreadyCancelled_ShouldThrow()
    {
        var sale = Sale.Create(Guid.NewGuid(), SalePaymentType.Efectivo, cashRegisterId: Guid.NewGuid());
        sale.Cancel();

        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.Sales.Setup(r => r.GetWithDetailsAsync(sale.Id)).ReturnsAsync(sale);

        var action = async () => await _saleService.CancelAsync(sale.Id, Guid.NewGuid());

        await action.Should().ThrowAsync<InvalidEntityStateException>();
    }

    [Fact]
    public async Task CancelAsync_WithNonExistentSale_ShouldThrow()
    {
        _mockUow.Mock.Setup(u => u.ExecuteTransactionAsync(It.IsAny<Func<Task>>())).Returns<Func<Task>>(async action => await action());
        _mockUow.Sales.Setup(r => r.GetWithDetailsAsync(It.IsAny<Guid>())).ReturnsAsync((Sale?)null);

        var action = async () => await _saleService.CancelAsync(Guid.NewGuid(), Guid.NewGuid());

        await action.Should().ThrowAsync<NotFoundException>();
    }
}
