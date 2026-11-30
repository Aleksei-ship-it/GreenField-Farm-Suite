using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace FishingAlmanac.UI;

/// <summary>Base state: closes on Escape when the config allows it.</summary>
public abstract class AlmanacUiState : UIState
{
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        AlmanacConfig config = ModContent.GetInstance<AlmanacConfig>();
        if (config != null && config.CloseWithEscape
            && Main.keyState.IsKeyDown(Keys.Escape)
            && !Main.oldKeyState.IsKeyDown(Keys.Escape))
        {
            IngameFancyUI.Close();
        }
    }
}

public sealed class UiButton : UIElement
{
    private readonly string label;
    private readonly Action onClick;
    private readonly float scale;
    private readonly bool active;

    public UiButton(string label, float x, float y, float width, float height, Action onClick, float scale = 0.85f, bool active = false)
    {
        this.label = label;
        this.onClick = onClick;
        this.scale = scale;
        this.active = active;

        Left.Set(x, 0f);
        Top.Set(y, 0f);
        Width.Set(width, 0f);
        Height.Set(height, 0f);
    }

    public override void LeftClick(UIMouseEvent evt)
    {
        onClick?.Invoke();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        CalculatedStyle dims = GetDimensions();
        Color body = active
            ? new Color(92, 74, 44, 245)
            : IsMouseHovering ? new Color(58, 70, 92, 245) : new Color(40, 48, 66, 235);
        Color border = active ? new Color(242, 204, 126, 255) : new Color(176, 190, 210, 255);

        Utils.DrawInvBG(spriteBatch, dims.ToRectangle(), body);
        Utils.DrawRect(spriteBatch, dims.ToRectangle(), border);
        Utils.DrawBorderString(
            spriteBatch,
            label,
            new Vector2(dims.X + dims.Width / 2f, dims.Y + dims.Height / 2f - 9f * scale),
            active ? new Color(255, 239, 194) : new Color(232, 238, 246),
            scale,
            0.5f,
            0f,
            int.MaxValue);
    }
}

public sealed class PageText : UIElement
{
    private readonly IReadOnlyList<string> lines;
    private readonly float scale;
    private readonly float lineHeight;
    private readonly Color color;
    private readonly float xOffset;

    public PageText(
        IReadOnlyList<string> lines,
        float scale,
        Color color,
        float x = 26f,
        float lineHeight = 30f,
        float left = 0f,
        float top = 0f,
        float width = 0f,
        float height = 0f,
        float widthPercent = 1f,
        float heightPercent = 1f)
    {
        this.lines = lines ?? Array.Empty<string>();
        this.scale = scale;
        this.color = color;
        this.xOffset = x;
        this.lineHeight = lineHeight;

        Left.Set(left, 0f);
        Top.Set(top, 0f);
        Width.Set(width, widthPercent);
        Height.Set(height, heightPercent);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        CalculatedStyle dims = GetDimensions();
        float y = dims.Y + 12f;
        foreach (string line in lines)
        {
            if (y > dims.Y + dims.Height - 12f)
                break;

            Utils.DrawBorderString(
                spriteBatch,
                line ?? "",
                new Vector2(dims.X + xOffset, y),
                color,
                scale,
                0f,
                0f,
                int.MaxValue);
            y += lineHeight;
        }
    }
}

