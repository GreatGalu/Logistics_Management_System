# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Proyecto Integrador · Tecnológico Nacional de México · Campus Monclova · Informática, III semestre

| Asignatura | Clave |
|---|---|
| Estructura de Datos | AED-1026 |
| Fundamentos / Ingeniería de Software | IFE-1015 |

Aplicación de escritorio (WinForms, .NET 10) para registrar envíos, despacharlos por prioridad, revertir operaciones, indexar paquetes por número de guía y calcular rutas óptimas de distribución. Todas las estructuras de datos están implementadas desde cero, sin `System.Collections.Generic` ni `System.Linq`.

## Integrantes

| Integrante | Rol | Responsabilidades en el código |
|---|---|---|
| **Heladio Gutierrez Aleman** | A · Arquitectura, ruteo y gestión | Dominio y TDAs, grafo ponderado, Dijkstra, QuickSort, banco de pruebas, interfaz gráfica |
| **Daniela Vianey García Padilla** | B · Gestión de datos, despacho y calidad | Pila de auditoría, cola de prioridad, ABB, búsqueda lineal, reconstrucción recursiva de rutas, servicio de orquestación, Undo, pruebas unitarias, de integración y de estrés |

**Profesor:** Rubén Miguel Riojas Rodríguez · **Periodo:** Agosto–Diciembre 2026

## Requerimientos

### Funcionales
| ID | Requerimiento |
|---|---|
| RF-01 | Registrar un pedido con cliente, dirección, código postal, número de guía, descripción, peso y prioridad (Express o Estándar). |
| RF-02 | Rechazar números de guía duplicados y pesos menores o iguales a cero. |
| RF-03 | Despachar el siguiente pedido según prioridad: Express antes que Estándar. |
| RF-04 | Asignar el pedido despachado a un vehículo respetando su capacidad de peso y de pedidos. |
| RF-05 | Revertir la última operación (registro o despacho) mediante una pila de auditoría. |
| RF-06 | Buscar un paquete por número de guía en tiempo O(log n) promedio. |
| RF-07 | Listar el catálogo de pedidos con su estado. |
| RF-08 | Calcular la ruta óptima entre dos nodos de la red logística y mostrar la hoja de ruta. |
| RF-09 | Ejecutar un banco de pruebas de rendimiento con 10,000 a 100,000 registros y exportar los resultados a CSV. |

### No funcionales
| ID | Requerimiento |
|---|---|
| RNF-01 | Las estructuras de datos se implementan desde cero, sin colecciones nativas del lenguaje. |
| RNF-02 | Las referencias huérfanas se nulifican al extraer elementos, para no retener memoria. |
| RNF-03 | La interfaz no contiene lógica de negocio; toda operación se delega a `LogisticsService`. |
| RNF-04 | El sistema se ejecuta en Windows 10/11 con .NET 10. |
| RNF-05 | El código está cubierto por pruebas automatizadas de casos límite. |

## Requisitos para compilar

- Windows 10 u 11
- [SDK de .NET 10](https://dotnet.microsoft.com/download)
- Opcional: Visual Studio 2026, o Visual Studio Code con la extensión C# Dev Kit

## Compilación y ejecución

```bash
git clone https://github.com/GreatGalu/Logistics_Management_System.git
cd Logistics_Management_System

dotnet build
dotnet run --project Logistics_Management_System
```

En Visual Studio: abrir `Logistics_Management_System.slnx` y presionar **F5**.

### Pruebas

```bash
dotnet test                                    # todas las pruebas
dotnet test --filter "Category!=Stress"        # sin las pruebas de estrés
dotnet test --filter "Category=Stress"         # solo estrés (100,000 elementos)
```

## Arquitectura

El sistema está organizado en capas. Cada capa solo depende de las que están debajo de ella:

```
UI (MainForm)                     Interfaz WinForms, sin lógica de negocio
        │
Services (LogisticsService)       Orquesta registro, despacho, Undo, búsqueda y ruteo
        │
Algorithms  ·  DataStructures     Dijkstra, QuickSort, búsquedas · Pila, Heap, ABB, Grafo
        │
Domain                            Entidades, enumeraciones e interfaces (TDAs)
```

```
Logistics_Management_System/
├── Domain/
│   ├── Entities/        AuditRecord, Customer, LogisticsNode, Order, Package, RoadEdge, Vehicle
│   ├── Enums/           AuditAction, LogisticsNodeType, OrderStatus, ShipmentPriority
│   └── Interfaces/      IGraph, IPackageIndex, IPriorityQueue, IStack
├── DataStructures/      LinkedAuditStack, MinHeapPriorityQueue, PackageBinarySearchTree, WeightedGraph
├── Algorithms/          DijkstraRouter, RecursivePathReconstructor, PackageQuickSorter, LinearPackageSearcher
├── Benchmarks/          RandomPackageGenerator, PerformanceBenchmarkRunner, CsvBenchmarkExporter
├── Services/            LogisticsService
├── UI/                  MainForm
└── Program.cs
Logistics_Management_System.Tests/
├── DataStructures/      Pruebas unitarias de pila, heap, ABB y grafo
├── Algorithms/          Pruebas unitarias de Dijkstra, reconstrucción, QuickSort y búsqueda lineal
├── Domain/              Pruebas de entidades (paquete, pedido, vehículo)
├── Integration/         Pruebas de integración de LogisticsService
└── Stress/              Pruebas de estrés con 100,000 elementos
```

## Estructuras de datos y algoritmos

| Componente | Implementación | Uso en el sistema | Complejidad temporal | Espacio |
|---|---|---|---|---|
| `LinkedAuditStack<T>` | Pila con nodos enlazados | Historial de auditoría y Undo | Push / Pop / Peek: O(1) | O(n) |
| `MinHeapPriorityQueue<T>` | Montículo binario mínimo sobre arreglo dinámico | Despacho por prioridad y cola de Dijkstra | Enqueue / Dequeue: O(log n) | O(n) |
| `PackageBinarySearchTree` | Árbol binario de búsqueda por número de guía | Indexación y búsqueda de paquetes | Insert / Search / Delete: O(log n) promedio, O(n) peor caso | O(n) |
| `WeightedGraph` | Grafo dirigido con listas de adyacencia enlazadas | Red logística | AddEdge: O(1) | O(V + E) |
| `DijkstraRouter` | Dijkstra con min-heap propio | Ruta óptima | O((V + E) log V) | O(V) |
| `RecursivePathReconstructor` | Reconstrucción recursiva por predecesores | Hoja de ruta del transportista | O(V) | O(V) |
| `PackageQuickSorter` | QuickSort in-place, pivote en el último elemento | Ordenar por peso, código postal o prioridad | O(n log n) promedio, O(n²) peor caso | O(log n) pila de recursión |
| `LinearPackageSearcher` | Búsqueda secuencial | Comparación contra el ABB | O(n) | O(1) |

**Undo con borrado perezoso:** al revertir un registro, el pedido se marca como `Cancelled` y se descarta cuando sale del heap. Así se evita una eliminación arbitraria en O(n) dentro del montículo.

## Banco de pruebas de rendimiento

Desde la pestaña **Benchmarks** de la aplicación se mide el tiempo real y el tiempo de CPU de QuickSort y del ABB con 10,000, 50,000 y 100,000 registros. Los resultados se exportan automáticamente a un archivo CSV en el Escritorio.

## Flujo de trabajo en Git

- `master` contiene siempre código que compila.
- Cada funcionalidad se desarrolla en una rama `feature/...` o `fix/...` y se integra mediante Pull Request.
- Los mensajes de commit siguen la convención `tipo(alcance): descripción` (`feat`, `fix`, `test`, `docs`, `refactor`).

## Entregables

- Documento técnico (PDF): [enlace]
- Video demostrativo (YouTube): [enlace]
