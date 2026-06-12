# DevelopmentChallenge — Refactorización de FormaGeometrica

## Descripción

Este proyecto es una refactorización de un sistema de reporte de formas geométricas, aplicando principios SOLID y programación orientada a objetos. El punto de partida era una única clase `FormaGeometrica` con lógica condicional (`if`/`switch`) para manejar distintos tipos de forma e idiomas dentro del método `Imprimir`. El objetivo de la refactorización es que agregar una nueva forma geométrica o un nuevo idioma no requiera modificar el código existente: solo crear una clase nueva.

## Cambios principales

### Arquitectura aplicada

**`FormaGeometrica`** pasó de ser una clase concreta con toda la lógica a una clase abstracta que expone:
- Los contratos `CalcularArea()`, `CalcularPerimetro()` y `TipoId` que cada forma concreta implementa.
- El método estático `Imprimir(List<FormaGeometrica> formas, int idioma)`, cuya firma pública no cambió. Internamente itera las formas de manera polimórfica, sin ningún `if` ni `switch` por tipo de forma ni por idioma.

**Formas concretas** — cada una en su propio archivo, calculando su propia geometría:
- `Cuadrado`
- `Circulo`
- `TrianguloEquilatero`
- `Trapecio` — forma nueva, agregada para cumplir el TODO original. Implementada como trapecio isósceles; su constructor recibe `baseMayor`, `baseMenor` y `lado`.

**`IProveedorTexto`** — interfaz con un único método `ObtenerTexto(string clave)` que desacopla los textos del reporte del método `Imprimir`. Hay una implementación por idioma:
- `TextoCastellano`
- `TextoIngles`
- `TextoItaliano` — idioma nuevo, agregado para cumplir el TODO original.

**`ProveedorTextoFactory`** — devuelve la implementación de `IProveedorTexto` correspondiente al código de idioma recibido. Expone un método `Registrar()` que permite incorporar un idioma adicional en tiempo de ejecución sin modificar ninguna clase existente.

## Requisitos

- .NET Framework 4.6.2 o superior
- Visual Studio 2019 o superior (para la opción A o para restaurar paquetes NuGet)

## Cómo compilar y correr los tests

Los comandos siguientes se ejecutan desde la carpeta `Source/`, que es la raíz de la solución.

### Opción A — Visual Studio (recomendado)

1. Abrir `DevelopmentChallenge.sln`.
2. **Build > Rebuild Solution**.
3. **Test > Test Explorer > Run All Tests**.

Resultado esperado: 11 tests, todos en verde.

### Opción B — PowerShell

Reemplazá `<RutaVS>` por la ruta de instalación de Visual Studio en tu máquina. La ruta típica es algo como `C:\Program Files\Microsoft Visual Studio\2022\Community` (o `Enterprise` / `Professional` según la edición instalada).

```powershell
# 1. Compilar
& "<RutaVS>\MSBuild\Current\Bin\MSBuild.exe" "DevelopmentChallenge.sln" /t:Rebuild /p:Configuration=Debug

# 2. Correr los tests
& "<RutaVS>\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" "DevelopmentChallenge.Data.Tests\bin\Debug\DevelopmentChallenge.Data.Tests.dll"
```

Resultado esperado: `Total tests: 11 | Passed: 11`.

## Estructura del proyecto

```
Source/
├── DevelopmentChallenge.sln
├── DevelopmentChallenge.Data/
│   ├── Classes/
│   │   ├── FormaGeometrica.cs          # clase abstracta base + método Imprimir
│   │   ├── Cuadrado.cs
│   │   ├── Circulo.cs
│   │   ├── TrianguloEquilatero.cs
│   │   ├── Trapecio.cs                 # forma nueva
│   │   ├── IProveedorTexto.cs          # interfaz de localización
│   │   ├── TextoCastellano.cs
│   │   ├── TextoIngles.cs
│   │   ├── TextoItaliano.cs            # idioma nuevo
│   │   └── ProveedorTextoFactory.cs
│   └── DevelopmentChallenge.Data.csproj
└── DevelopmentChallenge.Data.Tests/
    ├── DataTests.cs                    # 11 tests: 6 originales + 5 nuevos
    └── DevelopmentChallenge.Data.Tests.csproj
```
