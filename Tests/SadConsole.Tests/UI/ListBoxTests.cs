using Microsoft.VisualStudio.TestTools.UnitTesting;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace SadConsole.Tests.UI;

[TestClass]
public class ListBoxTests
{
    [TestInitialize]
    public void Setup()
    {
        new BasicGameHost();
    }

    /// <summary>
    /// Regression test for GitHub issue #383.
    /// Removing items while scrolled to the bottom must not leave the
    /// scroll bar value above its new maximum, which made the grip draw
    /// outside of the scroll bar and throw IndexOutOfRangeException.
    /// </summary>
    [TestMethod]
    public void RemoveItems_ScrolledToBottom_DoesNotThrow()
    {
        var console = new ControlsConsole(60, 15);
        var list = new ListBox(20, 10) { Position = (1, 1) };

        for (int i = 0; i < 15; i++)
            list.Items.Add($"item {i}");

        console.Controls.Add(list);
        list.UpdateAndRedraw(System.TimeSpan.Zero);

        list.ScrollBar.Value = list.ScrollBar.MaximumValue;

        list.Items.RemoveAt(list.Items.Count - 1);
        list.Items.RemoveAt(list.Items.Count - 1);
        list.Items.RemoveAt(list.Items.Count - 1);

        Assert.IsTrue(list.ScrollBar.Value <= list.ScrollBar.MaximumValue);
    }

    private static ListBox CreateList(params string[] items)
    {
        var list = new ListBox(20, 10);
        foreach (string item in items)
            list.Items.Add(item);
        return list;
    }

    [TestMethod]
    public void InsertBeforeSelected_KeepsSelectedIndexOnItem()
    {
        ListBox list = CreateList("a", "b", "c");
        list.SelectedIndex = 1;

        list.Items.Insert(0, "x");

        Assert.AreEqual("b", list.SelectedItem);
        Assert.AreEqual(2, list.SelectedIndex);
    }

    [TestMethod]
    public void InsertAfterSelected_KeepsSelectedIndex()
    {
        ListBox list = CreateList("a", "b", "c");
        list.SelectedIndex = 1;

        list.Items.Insert(2, "x");
        list.Items.Add("y");

        Assert.AreEqual("b", list.SelectedItem);
        Assert.AreEqual(1, list.SelectedIndex);
    }

    [TestMethod]
    public void RemoveBeforeSelected_KeepsSelectedIndexOnItem()
    {
        ListBox list = CreateList("a", "b", "c");
        list.SelectedIndex = 2;

        list.Items.RemoveAt(0);

        Assert.AreEqual("c", list.SelectedItem);
        Assert.AreEqual(1, list.SelectedIndex);
    }

    [TestMethod]
    public void RemoveSelected_WithEqualItemLeft_ClearsSelection()
    {
        ListBox list = CreateList("a", "b", "a");
        list.SelectedIndex = 2;

        list.Items.RemoveAt(2);

        Assert.AreEqual(-1, list.SelectedIndex);
        Assert.IsNull(list.SelectedItem);
    }

    [TestMethod]
    public void MoveItems_KeepsSelectedIndexOnItem()
    {
        ListBox list = CreateList("a", "b", "c", "d");
        list.SelectedIndex = 1;

        list.Items.Move(1, 3);
        Assert.AreEqual("b", list.SelectedItem);
        Assert.AreEqual(3, list.SelectedIndex);

        list.Items.Move(0, 3);
        Assert.AreEqual("b", list.SelectedItem);
        Assert.AreEqual(2, list.SelectedIndex);

        list.Items.Move(3, 0);
        Assert.AreEqual("b", list.SelectedItem);
        Assert.AreEqual(3, list.SelectedIndex);
    }

    [TestMethod]
    public void ReplaceSelected_ClearsSelection()
    {
        ListBox list = CreateList("a", "b", "c");
        list.SelectedIndex = 1;

        list.Items[1] = "x";

        Assert.AreEqual(-1, list.SelectedIndex);
        Assert.IsNull(list.SelectedItem);
    }

    [TestMethod]
    public void ScrollBar_LowerMaximum_ClampsValue()
    {
        var scrollBar = new ScrollBar(Orientation.Vertical, 8)
        {
            MaximumValue = 7,
        };
        scrollBar.Value = 7;

        int changed = 0;
        scrollBar.ValueChanged += (s, e) => changed++;

        scrollBar.MaximumValue = 5;

        Assert.AreEqual(5, scrollBar.Value);
        Assert.AreEqual(1, changed);
    }
}
