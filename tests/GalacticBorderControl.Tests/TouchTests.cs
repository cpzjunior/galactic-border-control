using System;
using System.Linq;
using GalacticBorderControl.Core;
using GalacticBorderControl.Input;
using GalacticBorderControl.Rendering;
using GalacticBorderControl.UI;
using Microsoft.Xna.Framework;
using Xunit;

namespace GalacticBorderControl.Tests;

public class PanelLensTests
{
    private readonly PanelLens _lens = new();

    private static TouchPoint Finger(int id, Rectangle at, bool started = false) => new(id, started, at.Center.ToVector2());

    private DeskPanel? Read(ShiftPhase phase, params TouchPoint[] touches)
    {
        _lens.Update(touches, phase);
        return _lens.Panel;
    }

    [Fact]
    public void A_panel_grows_while_the_finger_that_opened_it_is_down()
    {
        Assert.Equal(DeskPanel.Manifest, Read(ShiftPhase.Inspecting, Finger(1, DeskLayout.Manifest, started: true)));

        // Sliding uncovers the text, and a second finger changes nothing.
        Assert.Equal(DeskPanel.Manifest, Read(ShiftPhase.Inspecting, Finger(1, DeskLayout.Protocol)));
        Assert.Equal(DeskPanel.Manifest, Read(ShiftPhase.Inspecting, Finger(1, DeskLayout.Protocol), Finger(2, DeskLayout.Belt, started: true)));
        Assert.Null(Read(ShiftPhase.Inspecting, Finger(2, DeskLayout.Belt)));
        Assert.Equal(DeskPanel.Crate, Read(ShiftPhase.Inspecting, Finger(3, DeskLayout.Belt, started: true)));
    }

    [Fact]
    public void Nothing_grows_outside_an_inspection()
    {
        foreach (var phase in Enum.GetValues<ShiftPhase>().Where(phase => phase != ShiftPhase.Inspecting))
        {
            Assert.Null(Read(phase, Finger(1, DeskLayout.Manifest, started: true)));
        }

        // The clock may end an inspection with a finger on the paper.
        Read(ShiftPhase.Inspecting, Finger(2, DeskLayout.Manifest, started: true));
        Assert.Null(Read(ShiftPhase.Report, Finger(2, DeskLayout.Manifest)));
        Assert.Null(Read(ShiftPhase.Inspecting, Finger(2, DeskLayout.Manifest)));
    }

    [Fact]
    public void Stamps_the_pause_button_and_panels_never_overlap()
    {
        foreach (var button in DeskLayout.Buttons(ShiftPhase.Inspecting, hasScanner: true))
        {
            Assert.Null(DeskLayout.PanelAt(button.Center.ToVector2()));
            Assert.Null(DeskLayout.PanelAt(new Vector2(button.Center.X, button.Top)));
        }

        Assert.True(TouchLayout.IsOnPause(TouchLayout.Pause));
        Assert.Null(DeskLayout.PanelAt(TouchLayout.Pause));
        Assert.False(TouchLayout.IsOnPause(DeskLayout.Protocol.Center.ToVector2()));
    }
}

public class TouchMenuButtonTests
{
    /// <summary>The widest menus (the equipment) go from here to 1280 minus here.</summary>
    private const float RowsStart = 210f;

    [Theory]
    [InlineData(0f, -60f, MenuButton.Up)]
    [InlineData(20f, 60f, MenuButton.Down)]
    [InlineData(-90f, 10f, MenuButton.Left)]
    [InlineData(40f, -30f, MenuButton.Right)]
    public void The_side_of_the_pad_gives_the_direction(float x, float y, MenuButton expected) =>
        Assert.Equal(expected, TouchLayout.MenuButtonAt(TouchLayout.MenuPad + new Vector2(x, y)));

    [Fact]
    public void The_middle_of_the_pad_and_the_rows_are_not_buttons()
    {
        Assert.Null(TouchLayout.MenuButtonAt(TouchLayout.MenuPad));
        for (var y = 0f; y < 720f; y += 4f)
        {
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(RowsStart, y)));
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(1280f - RowsStart, y)));
        }
    }

    [Fact]
    public void A_button_counts_once_per_press()
    {
        Assert.Equal(MenuButton.Confirm, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuConfirm) }));
        Assert.Equal(MenuButton.Back, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuBack) }));
        Assert.Null(TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, false, TouchLayout.MenuConfirm) }));
    }

    [Fact]
    public void Lowered_buttons_are_pressed_where_they_are_drawn()
    {
        var lowered = new[] { new TouchPoint(1, true, TouchLayout.MenuPad + new Vector2(0f, 60f + TouchLayout.LowMenuShift)) };

        Assert.Equal(MenuButton.Down, TouchLayout.PressedMenuButton(lowered, TouchLayout.LowMenuShift));
        Assert.True(TouchLayout.MenuPad.Y + TouchLayout.LowMenuShift + TouchLayout.MenuPadRadius <= 720f);
        Assert.True(TouchLayout.MenuConfirm.Y + TouchLayout.LowMenuShift + TouchLayout.MenuConfirmRadius <= 720f);
    }
}
