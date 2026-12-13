# Tip Calculator

A .NET MAUI app modeled after AddMasterPro. Enter a bill amount and select
15%, 18%, or 20% to see the tip and total. Clear resets the calculator.
Amounts use the device's current number and currency format.

Install the .NET 8 SDK and the MAUI workload (`dotnet workload install maui`),
then open `lsTipCalculator.csproj` in a MAUI-capable IDE or run, for example,
`dotnet build -f net8.0-android`. Android builds require the Android SDK;
iOS and Mac Catalyst builds require a Mac with Xcode.