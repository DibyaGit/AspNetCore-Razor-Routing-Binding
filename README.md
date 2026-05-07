# Advanced Razor Pages Application

This repository contains an ASP.NET Core Razor Pages application built as part of the Wipro NGA.NET Cohort training. It demonstrates advanced Razor Pages capabilities, focusing on handling complex data, creating reusable UI components, and setting up custom URL routing.

## 🚀 Key Features

* **Complex Model Binding:** Manages data relationships by binding a `Product` model that contains a nested list of `Category` objects.
* **Partial Views:** Uses a modular `_ProductSummary.cshtml` partial view to cleanly render individual product details within a larger list, promoting code reusability.
* **Custom Routing:** Implements custom route parameters (e.g., `/Details/{id}`) to seamlessly navigate to specific product information.

## 🛠️ Tech Stack

* **Framework:** .NET Core / ASP.NET Core (Razor Pages)
* **Language:** C#
* **Frontend:** HTML5, Razor Syntax (`.cshtml`)
* **Environment:** Visual Studio Code / .NET CLI

## 🏃‍♂️ How to Run Locally

1. Clone the repository to your local machine:
   ```bash
   git clone [https://github.com/yourusername/your-repo-name.git](https://github.com/yourusername/your-repo-name.git)
   ```
   Navigate to the project directory:

```bash
cd AdvancedRazorApp
```
Run the application using the .NET CLI:

```bash
dotnet run
```
Open your web browser and go to the localhost link shown in the terminal:

```text
http://localhost:5000/Products
```
* Structuring Razor Pages with clean separation between the Page (`.cshtml`) and the PageModel (`.cshtml.cs`).
* Using the `[BindProperty]` attribute to capture form submissions for nested data collections.
* Cleaning up HTML structures using Partial Views.
* Mapping custom routes to specific Razor Pages for better navigation.
