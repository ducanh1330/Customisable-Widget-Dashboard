using Dotnet_Assignment_2.Alerts.Models;
using Dotnet_Assignment_2.Widgets.Models;

namespace Dotnet_Assignment_2.Tests;

public class WidgetTests {
    [Test]
    public void CpuUsageWidgetConstructor_WithNoParams_ShouldCreateValidConstructor() {
        // Arrange & Act
        var widget = new CpuUsageWidget();

        // Assert
        Assert.Multiple(() => {
            Assert.That(widget.Name, Is.EqualTo("CpuUsageWidget"));
            Assert.That(widget.Enabled, Is.False);
            Assert.That(widget.ColumnPos, Is.Null);
            Assert.That(widget.RowPos, Is.Null);
            Assert.That(widget.ColumnSpan, Is.EqualTo(1));
            Assert.That(widget.RowSpan, Is.EqualTo(1));
        });
    }

    [Test]
    public void RemoveFromDashboard_ShouldRevertWidgetToOriginalState() {
        // Arrange
        var widget = new CpuUsageWidget();
        widget.Enabled = true;
        widget.ColumnPos = 1;
        widget.RowPos = 1;

        // Act
        widget.RemoveFromDashboardCommand.Execute(null);

        // Assert
        Assert.Multiple(() => {
            Assert.That(widget.Enabled, Is.False);
            Assert.That(widget.ColumnPos, Is.Null);
            Assert.That(widget.RowPos, Is.Null);
        });
    }
}
