# 📊 Dynamic Chart Generator

An interactive full-stack web application built with **ASP.NET MVC**, **C#**, **jQuery**, and **Bootstrap** that allows users to input custom datasets dynamically and generate downloadable charts across **16 different chart formats** without page reloads.

---

## ✨ Key Features

- **16 Supported Chart Types:** Grouped cleanly into four categories:
  - **Column & Bar:** Column, Bar, Stacked Column, Stacked Bar
  - **Line & Area:** Line, Spline (Smooth Line), Step Line, Area, Spline Area
  - **Circular & Funnel:** Pie, Doughnut, Funnel, Pyramid
  - **Point & Radial:** Point (Scatter), Radar, Polar
- **Dynamic Data Entry Table:** Add or delete `X-Axis` and `Y-Axis` rows on the fly using jQuery event delegation.
- **Custom Chart Titles:** Personalize every chart with a custom heading before rendering.
- **Asynchronous Chart Generation:** Submits dataset arrays via jQuery AJAX with ASP.NET MVC model binding to render charts smoothly without refreshing the page.
- **One-Click PNG Download:** Export and save generated charts directly as `.png` images.

---

## 🛠️ Tech Stack

- **Backend:** C#, ASP.NET MVC 5 (.NET Framework), `System.Web.Helpers.Chart`
- **Frontend:** HTML5, CSS3, Bootstrap, JavaScript, jQuery (AJAX)
- **IDE:** Visual Studio

---

## ⚙️ How It Works

1. **Frontend Input:** Users select a chart type, enter an optional chart title, and dynamically add or remove `X-Axis` and `Y-Axis` key-value rows in the responsive Bootstrap table.
2. **AJAX Submission:** On clicking **Generate**, jQuery collects the `xAxis` and `yAxis` arrays and sends an asynchronous POST request to the MVC controller.
3. **Server-Side Rendering:** The C# controller processes the arrays using `System.Web.Helpers.Chart`, generates the chart as a PNG byte array, and returns it as a Base64-encoded string.
4. **Instant Preview & Download:** The frontend renders the Base64 image immediately and enables a **Download Chart** button for local saving.

---

## 🚀 Getting Started (Run Locally)

### Prerequisites
- [Visual Studio](https://microsoft.com) (with the **ASP.NET and web development** workload installed)
- .NET Framework (4.7.2 or higher)

### Installation Steps
1. **Clone the repository:**
   ```bash
   git clone https://github.com
   ```
2. **Open the solution:**
   - Navigate to the cloned folder and double-click `Chart_Generator.slnx` to open it in Visual Studio.
3. **Restore NuGet packages:**
   - Right-click the solution in **Solution Explorer** and select **Restore NuGet Packages**.
4. **Run the application:**
   - Press `F5` (or click **IIS Express**) to launch the app in your browser.

---

## 👤 Author

**Sujith Diddy**
- LinkedIn: [Connect with me on LinkedIn](https://www.linkedin.com/in/diddy-sujith-270035324/)
