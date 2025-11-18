# PremiumCalculator.MVC

## Overview
ASP.NET Core MVC application that calculates monthly insurance premium using occupation rating factors.

## Run
1. `dotnet restore`
2. `dotnet run` (run the MVC project)
3. Open the browser at the URL printed in the console (e.g. https://localhost:5001)

## Test
- Create a xUnit project `PremiumCalculator.Tests` and run `dotnet test`.

## Formula
Monthly Premium = ((DeathSumInsured * OccupationFactor * AgeNextBirthday) / 1000) * 12
