# 💼 Mzansi Tech Contractors — Payroll Management System

![C#](https://img.shields.io/badge/C%23-.NET_Framework-blue?logo=csharp)
![Visual Studio](https://img.shields.io/badge/IDE-Visual_Studio_2022-purple?logo=visualstudio)
![MSTest](https://img.shields.io/badge/Testing-MSTest-green)
![Status](https://img.shields.io/badge/Tests-6%2F6_Passing-brightgreen)

A fully tested Windows Forms payroll application built in C#, demonstrating
a complete software testing lifecycle — from unit testing individual methods
through to integration and system testing of the full application workflow.

---

## 🧠 Why I Built This

I wanted to build a project that went beyond just making something that "works"
and instead focused on building something that is **provably correct**.

The goal was to practise separating business logic from the UI layer, and then
demonstrate how to test that logic at every stage using MSTest — showing that
each calculation is independently verifiable before the whole system is tested
end to end.

---

## ✨ Features

- Clean **Windows Forms** UI for entering contractor details
- Fully separated **PayrollCalculator** business logic class
- Real South African payroll rules: UIF, PAYE with dependent rebate, Membership Fee
- Input validation with user-friendly error messages
- **6 automated tests** covering every calculation method and the full workflow
- Test output logged to Visual Studio Test Explorer via `TestContext`

---

## 🧮 Payroll Calculations

| Calculation | Formula |
|---|---|
| **Gross Pay** | Hours Worked × R950.00 |
| **UIF Deduction** | Gross Pay × 1% |
| **PAYE Deduction** | (Gross − (Gross × 0.0575 × Dependants)) × 25% |
| **Membership Fee** | Gross Pay × 13% |
| **Net Pay** | Gross − UIF − PAYE − Membership Fee |

---

## 🏗️ Project Structure
