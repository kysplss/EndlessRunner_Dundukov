# EndlessRunner_Dundukov — практическая работа №4
Автор: Dundukov Nikita. Unity 6, Android.

1. Распаковать архив, Unity Hub → Add project from disk → выбрать папку с Assets, Packages, ProjectSettings.
2. Дождаться компиляции. Сцена создаётся автоматически; если нет, Endless Runner → Create Scene. Открыть Assets/Scenes/Runner.unity.
3. Play. Пробел/стрелка вверх — прыжок, стрелка вниз — подкат. На телефоне верхняя половина экрана или свайп вверх — прыжок, нижняя или свайп вниз — подкат.
4. Если ввод не работает: Project Settings → Player → Active Input Handling → Both или Input Manager (Old), перезапустить редактор.
5. Для APK установить Android Build Support, SDK/NDK, OpenJDK; переключить платформу в Build Profiles, затем Endless Runner → Build Android APK.

Profiler: в Assets/ScriptableObjects/GameConfig переключить usePool между true и false перед запуском. Window → Analysis → Profiler; записать сопоставимые 30-секундные прогоны, сравнить CPU и GC Alloc. Не считать все аллокации устранёнными: UI и корутины также могут выделять память. Сохранить реальные скриншоты.

Препятствия: красный блок — прыжок, фиолетовый верхний барьер — подкат, тёмная зона ямы — прыжок (опасная зона, не физический разрыв земли). Монета +5, время +1/сек. Слой Player взаимодействует с Coin, иначе триггер не сработает. Графика минималистичная геометрическая, интерфейс на английском. Unity UI Text вместо TMP.


Исправление Unity 6: если сцена не открылась, остановите Play и выберите Endless Runner → Create Scene. При ошибке ввода установите Edit → Project Settings → Player → Active Input Handling → Both и перезапустите редактор. Для просмотра выберите Game и портретное соотношение 9:16.
