# VB.NET Practice

Small VB.NET exercises collected in one console app, with `Option Strict` enabled.

## Exercises

| Menu | Exercise | Concepts |
|---|---|---|
| 1 | Calculator (`+ - * /`), rejects division by zero | `Select Case`, exceptions |
| 2 | Grade letter from a score of 0 to 100 | Ranges, input validation |
| 3 | Sort numbers with bubble sort | Arrays, nested loops |

Grades: A from 85, B from 70, C from 55, D from 40, E below 40.

## Example

```
Latihan VB.NET
1. Kalkulator
2. Predikat nilai
3. Urutkan angka (bubble sort)
0. Keluar
Pilihan: 3
Angka, pisahkan dengan spasi: 5 2 9 1
Terurut: 1 2 5 9
```

Use a dot for decimals.

## Tech Stack

VB.NET, .NET 8

## Project Structure

| File | Role |
|---|---|
| `Latihan/Program.vb` | Menu and input |
| `Latihan/Soal.vb` | Exercise logic |

## Getting Started

Clone the repository:

```bash
git clone https://github.com/rifkihariyanto25/vbnet-practice.git
cd vbnet-practice
```

Requires the .NET 8 SDK.

```
dotnet run --project Latihan
```
