# Практики по Unity

[Открыть все три работы в браузере](https://zaddebroni.github.io/UnityHomework/)

| Работа | Запуск | Основной скрипт C# |
| --- | --- | --- |
| 1. Цифровой корень | [Играть](https://zaddebroni.github.io/UnityHomework/HW1/) | [DigitalRoot.cs](Sources/HW1/DigitalRoot.cs) |
| 2. Танцующие кубики | [Смотреть](https://zaddebroni.github.io/UnityHomework/HW2/) | [CubeManager.cs](Sources/HW2/CubeManager.cs) |
| 3. Фрактал Ньютона | [Смотреть](https://zaddebroni.github.io/UnityHomework/HW3/) | [NewtonFractal.cs](Sources/HW3/NewtonFractal.cs) |

## Что искать в коде

1. **Цифровой корень.** Метод `Root` складывает цифры числа, пока не останется одна. Метод `Answer` проверяет чётность, обновляет серию и сохраняет рекорд в `PlayerPrefs`.
2. **Танцующие кубики.** `CubeManager` находит кубики по компоненту [RotationMonday](Sources/HW2/RotationMonday.cs). В `UpdateRotationJob.Execute` каждый кубик поворачивается и прыгает со сдвигом по времени, зависящим от его позиции. [HseTools.cs](Sources/HW2/Editor/HseTools.cs) создаёт сетку кубиков в редакторе Unity. За основу взят учебный проект преподавателя.
3. **Фрактал Ньютона.** `DrawFractalJob.Execute` обрабатывает один пиксель. Метод `GetColor` определяет, к какому корню уравнения z³ = 1 сходится точка. От числа итераций зависит яркость.

В [Sources](Sources/) лежат C#-скрипты. Сцены, префабы и настройки проектов Unity в репозиторий не входят.
