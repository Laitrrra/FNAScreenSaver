using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;
using FNAScreenSaver.Classes;

namespace FNAScreenSaver
{
    /// <summary>
    /// Основной класс игры
    /// </summary>
    public class Game : Microsoft.Xna.Framework.Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D snowflakeTexture;
        private Texture2D backgroundTexture;

        private List<Snowflake> snowflakes;
        private Random random;

        private int screenWidth;
        private int screenHeight;

        const int SnowflakesCount = 1500;
        const int MinSnowflakeSize = 10;
        const int MaxSnowflakeSize = 50;
        const int MinFallSpeed = 2;
        const int MaxFallSpeed = 10;

        public Game()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;

            graphics.IsFullScreen = true;

            snowflakes = new List<Snowflake>();
            random = new Random();

            graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            graphics.HardwareModeSwitch = false;
            graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            base.Initialize();

            screenHeight = graphics.PreferredBackBufferHeight;
            screenWidth = graphics.PreferredBackBufferWidth;

            CreateSnowflakes();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            snowflakeTexture = Content.Load<Texture2D>("snow");
            backgroundTexture = Content.Load<Texture2D>("background");
        }

        private void CreateSnowflakes()
        {
            for (var i = 0; i < SnowflakesCount; i++)
            {
                snowflakes.Add(new Snowflake
                {
                    X = random.Next(0, screenWidth),
                    Y = random.Next(-screenHeight, 0),
                    Size = random.Next(MinSnowflakeSize, MaxSnowflakeSize + 1),
                    Speed = random.Next(MinFallSpeed, MaxFallSpeed + 1)
                });
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().GetPressedKeys().Length > 0)
            {
                Exit();
            }

            var mouseState = Mouse.GetState();
            if (mouseState.LeftButton == ButtonState.Pressed ||
                mouseState.RightButton == ButtonState.Pressed ||
                mouseState.MiddleButton == ButtonState.Pressed)
            {
                Exit();
            }

            foreach (var snowflake in snowflakes)
            {
                snowflake.Y += snowflake.Speed;

                if (snowflake.Y > screenHeight)
                {
                    snowflake.Y = -snowflake.Size;
                    snowflake.X = random.Next(0, screenWidth);
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();
            spriteBatch.Draw(
                backgroundTexture,
                new Rectangle(0, 0, screenWidth, screenHeight),
                Color.White
            );
            spriteBatch.End();

            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);

            foreach (var snowflake in snowflakes)
            {
                spriteBatch.Draw(
                    snowflakeTexture,
                    new Rectangle(snowflake.X, snowflake.Y, snowflake.Size, snowflake.Size),
                    Color.White
                );
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}