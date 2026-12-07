# Operation Systems Labs

## Кузнецов Артемий Кириллович КИ25-21б — вариант 7

Нужен [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0). Откройте терминал/командую строку (консоль) в папке проекта `OperationSystemLabs`.

### Запустить программу

```bash
dotnet run --project FirstLab/FirstLab.csproj
```

### Запустить тесты

```bash
dotnet test FirstLab.Tests/FirstLab.Tests.csproj
```

### Собрать релиз для Windows x64

```bash
dotnet publish FirstLab/FirstLab.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./release/win-x64
```

Готовая программа: `release/win-x64/FirstLab.exe`. На другом компьютере .NET не нужен.
