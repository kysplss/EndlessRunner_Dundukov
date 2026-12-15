# EndlessRunner_Dundukov — практическая работа №4
Автор: Дундуков Никита
# Endless Runner


2D-раннер на Unity 6 для Android. Практическая работа № 4, автор: Дундуков Никита.

Персонаж бежит сам, нужно уклоняться от препятствий и собирать монеты. Со временем скорость растёт.

Управление
Прыжок: пробел, ↑, свайп вверх или тап по верху экрана
Подкат: ↓, свайп вниз или тап по низу экрана
Запуск
Открыть папку проекта через Unity Hub.
Сцена создастся сама. Если нет: Endless Runner → Create Scene.
Открыть Assets/Scenes/Runner.unity и нажать Play.

Сборка APK: переключить платформу на Android, затем Endless Runner → Build Android APK.

Архитектура
GameManager — счёт, скорость, рекорд, Game Over
PlayerController — ввод, прыжок, подкат
Spawner — создаёт препятствия и монеты по таймеру
ObjectPool — переиспользует объекты вместо Instantiate/Destroy
RunnerItem — движение препятствий и монет, столкновения с игроком
TrackScroll — прокрутка дороги
GameConfig — ScriptableObject с настройками: скорость, интервал спавна, размер пулов
RunnerSetup — создаёт сцену и префабы, собирает APK
Слои

Используются слои Player, Ground, Obstacle, Coin. В Layer Collision Matrix включены только взаимодействия игрока с землёй, препятствиями и монетами.

Профилирование

Флаг usePool в GameConfig переключает Object Pool и Instantiate/Destroy, чтобы сравнить оба режима в Profiler.
