# Async & Await — Running Tasks Together

20 упражнения по C# в един конзолен проект за .NET 8. Всяка задача има собствен файл и входна точка `ExerciseNN.Program`.

## Стартиране

Отвори `ConcurrentTasksExercises.csproj` във Visual Studio. В **Properties → Application → General → Startup object** избери `Exercise01.Program` до `Exercise20.Program` и стартирай проекта. По подразбиране се изпълнява задача 01.

За стартиране през терминала изпълни командите от папката на проекта. Смени `08` с номера на задачата.

```powershell
dotnet build -t:Rebuild -p:StartupObject=Exercise08.Program
dotnet bin/Debug/net8.0/ConcurrentTasksExercises.dll
```

- Задачи 07, 12 и 16 използват публичния API на JSONPlaceholder и изискват интернет.
- За задача 11 пробвай `5000` и `1000`, за задача 12 — `1` и `10000`, а за задача 13 — `7` и `-3`.
- Задача 08 записва три файла с учебната програма. Задача 20 създава `log.txt` и го изчиства при всяко стартиране. Файловете са до изпълнимия файл, по подразбиране в `bin/Debug/net8.0/`.

## Задачи

1. [Two Coffees](Exercise01_TwoCoffees.cs)
2. [Make It Concurrent: Breakfast](Exercise02_Breakfast.cs)
3. [Fix the Bug: Still Slow](Exercise03_StillSlow.cs)
4. [Dice for Three Players](Exercise04_DiceForThreePlayers.cs)
5. [Make It Concurrent: Weather in Three Cities](Exercise05_WeatherInThreeCities.cs)
6. [Make It Concurrent: Grading in a Loop](Exercise06_GradingInALoop.cs)
7. [Three Posts at Once](Exercise07_ThreePostsAtOnce.cs)
8. [School Week Files](Exercise08_SchoolWeekFiles.cs)
9. [Fastest Pizza](Exercise09_FastestPizza.cs)
10. [Fix the Bug: WhenAny Returns a Task](Exercise10_WhenAnyReturnsATask.cs)
11. [Timeout](Exercise11_Timeout.cs)
12. [Download with a Timeout](Exercise12_DownloadWithATimeout.cs)
13. [Ticket Check](Exercise13_TicketCheck.cs)
14. [Fix the Bug: Lost Exception](Exercise14_LostException.cs)
15. [One Fails, the Others Finish](Exercise15_OneFailsTheOthersFinish.cs)
16. [Which Posts Exist?](Exercise16_WhichPostsExist.cs)
17. [Fix the Bug: await Inside lock](Exercise17_AwaitInsideLock.cs)
18. [Fitting Room](Exercise18_FittingRoom.cs)
19. [Fix the Bug: Forgotten Release](Exercise19_ForgottenRelease.cs)
20. [Safe Log File](Exercise20_SafeLogFile.cs)
