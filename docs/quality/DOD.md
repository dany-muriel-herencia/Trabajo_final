# Definition of Done (DoD)

Un incremento del Módulo de Ventas (POS) se considera **Done** cuando cumple:
1. Código implementado en Backend (.NET 9 Clean Architecture) y Frontend (Angular 19+) siguiendo `CODESTYLE.MD`.
2. Pruebas unitarias en `SaleServiceTests.cs` y escenarios Gherkin en `tests/features/ventas.feature` aprobados sin errores.
3. Pipeline de GitHub Actions (`ci.yml` y `gherkin-tests.yml`) en estado **Passing (verde)**.
4. Pull Request revisado y aprobado por al menos 1 revisor asignado (`Adrian Eliel Socualaya Feliciano`).
5. Integrado en `main` mediante PR (sin push directo) y listo para despliegue.
