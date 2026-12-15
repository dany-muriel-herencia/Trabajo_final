# SIV MAG — Sistema de Inventario y Ventas (Módulo de Ventas POS)

Repositorio de trazabilidad ágil, documentación técnica, pruebas automatizadas (xUnit + BDD/Gherkin) e integración continua (GitHub Actions) para la funcionalidad **Gestión de Ventas (Punto de Venta - POS)** del proyecto **SIV MAG**.

## Datos Académicos
* **Estudiante:** Dany Ronaldo Muriel Herencia (`2024-229048`)
* **Carrera Profesional:** Ingeniería en Informática y Sistemas
* **Facultad:** Ingeniería

## Equipo y Asignación de Usuarios (4 Integrantes)
1. **Dany Muriel Herencia** (`@dany-muriel-herencia`) — *Analista y Developer Frontend* (Admin / Owner)
2. **Willian Arturo Salazar Quispe** — *Developer Backend* (Write / Maintainer)
3. **Jhon Andrioly Zenteno Sosa** — *QA y Analista* (Write)
4. **Adrian Eliel Socualaya Feliciano** — *Code Reviewer / DevOps* (Maintain)

## Estructura del Repositorio
* `.github/` — Plantillas de Issues, Pull Requests y workflows de GitHub Actions (`ci.yml`, `gherkin-tests.yml`).
* `docs/` — Requerimientos, Historias de Usuario, Product Backlog, Sprint Planning, Testing y Calidad (`INVEST`, `DOR`, `DOD`).
* `tests/` — Escenarios BDD en Gherkin (`tests/features/ventas.feature`) y pruebas unitarias.
* `src/` — Código fuente de referencia del módulo de Ventas (Backend `.NET 9` y Frontend `Angular 19+`).
