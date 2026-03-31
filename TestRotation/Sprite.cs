/*
 * auteur : Loukian Platonov
 * date 31.03.2026
 * description : class Sprite qui s'occupera de la position, la taille, la rotation et la collision
 * source : https://dyn4j.org/2010/01/sat/
 */
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestRotation
{
    struct Point2F
    {
        public float X;
        public float Y;
        public Point2F(float x, float y)
        {
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// Sprite de base qui s'occupe de la position, de la taille, de la rotation et de la collision
    /// </summary>
    public class Sprite
    {
        protected Vector2 _position;
        protected Vector2 _size;
        protected Vector2 _scale;
        protected Texture2D _texture;
        protected float _rotation;
        
        // retirer
        protected bool _isActive;

        public Vector2 Position { get => _position; }
        public Texture2D Texture { get => _texture; set => _texture = value; }
        public int Width { get => (int)_size.X; set => _size.X = value; }
        public int Height { get => (int)_size.Y; set => _size.Y = value; }
        public Sprite(Vector2 position, Vector2 size, bool isActive = true)
        {
            _position = position;
            _size = size;
            _rotation = 0f;
            _scale = Vector2.Zero;
            _isActive = isActive;
        }

        // charge une texture (elle sera afficher par rapport au Size donner au Sprite)
        public void LoadContent(Texture2D texture)
        {
            _texture = texture;
            _scale = new Vector2(
                _size.X / _texture.Width,
                _size.Y / _texture.Height
            );
        }

        // créer une texture d'une couleur unie (elle sera afficher par rapport au Size donner au Sprite)
        public void LoadContent(GraphicsDevice graphicsDevice, Color color)
        {
            Texture2D texture = new Texture2D(graphicsDevice, 1, 1);
            texture.SetData(new[] { color });
            _texture = texture;
            _scale = new Vector2(
                _size.X / _texture.Width,
                _size.Y / _texture.Height
            );
        }

        // logique de l'objet (ici on fait juste tourner le sprite, mais on peut faire n'importe quoi d'autre)
        public virtual void Update(GameTime gameTime)
        {
            if (_isActive)
            {
                _rotation += 0.001f * (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            }
        }

        // affiche le sprite à l'écran
        public virtual void Draw(SpriteBatch spriteBatch)
        {

            spriteBatch.Draw(_texture, _position, null, Color.White, _rotation, new Vector2(_texture.Width / 2f, _texture.Height / 2f), _scale, SpriteEffects.None, 0f);
        }

        /// <summary>
        /// fonctions qui permet d'obtenir les coins du sprite en prenant compte de la rotation et la position
        /// </summary>
        /// <returns>array contenant les coins du sprite</returns>
        public Vector2[] GetCorners()
        {
            // centre du sprite
            Vector2 origin = new Vector2(_size.X / 2f, _size.Y / 2f);
            Vector2 topLeft = new Vector2(-origin.X, -origin.Y);
            Vector2 topRight = new Vector2(origin.X, -origin.Y);
            Vector2 bottomLeft = new Vector2(-origin.X, origin.Y);
            Vector2 bottomRight = new Vector2(origin.X, origin.Y);

            // matrice de rotation pour faire tourner les coins du sprite en fonction de la rotation du sprite
            Matrix rotationMatrix = Matrix.CreateRotationZ(_rotation);

            return new Vector2[]
            {
                Vector2.Transform(topLeft, rotationMatrix) + _position,
                Vector2.Transform(topRight, rotationMatrix) + _position,
                Vector2.Transform(bottomRight, rotationMatrix) + _position,
                Vector2.Transform(bottomLeft, rotationMatrix) + _position
            };
        }

        /// <summary>
        /// Vérifie si deux sprites sont en collision en utilisant l'algorithme de séparation d'axe (SAT)
        /// </summary>
        /// <param name="a">Le premier sprite</param>
        /// <param name="b">Le deuxième sprite</param>
        /// <returns>True si les sprites sont en collision, sinon false</returns>
        public static bool IsColliding(Sprite a, Sprite b)
        {
            return SAT(a.GetCorners(), b.GetCorners());
        }

        /// <summary>
        /// Algorithme de séparation d'axe (SAT - Separating Axis Theorem) pour vérifier la collision entre deux polygones convexes (ici les sprites sont considérés comme des polygones à 4 côtés)
        /// </summary>
        /// <param name="a">Les coins du premier polygone</param>
        /// <param name="b">Les coins du deuxième polygone</param>
        /// <returns>True si les polygones sont en collision, sinon false</returns>
        private static bool SAT(Vector2[] a, Vector2[] b)
        {
            // si aucun axe de séparation n'est trouvé pour les deux polygones, alors ils sont en collision sinon ils ne le sont pas
            return !HasSeparatingAxis(a, b) && !HasSeparatingAxis(b, a); // il y en as deux à vérifier car chaque objet peut avoir des orientations différentes et donc des axes de séparation différents
        }

        /// <summary>
        /// Vérifie s'il existe un axe de séparation entre deux polygones. Un axe de séparation est un axe sur lequel les projections des deux polygones ne se chevauchent pas, ce qui signifie qu'ils ne sont pas en collision.
        /// </summary>
        /// <param name="a">Les coins du premier polygone</param>
        /// <param name="b">Les coins du deuxième polygone</param>
        /// <returns>True si un axe de séparation est trouvé, sinon false</returns>
        private static bool HasSeparatingAxis(Vector2[] a, Vector2[] b)
        {
            for (int i = 0; i < a.Length; i++)
            {
                Vector2 p1 = a[i];
                Vector2 p2 = a[(i + 1) % a.Length]; // empêche de sortir du tableau pour le dernier point en revenant au premier

                Vector2 edge = p2 - p1;
                Vector2 axis = new Vector2(-edge.Y, edge.X); // perpendiculaire
       
                Project(a, axis, out float minA, out float maxA);
                Project(b, axis, out float minB, out float maxB);

                if (maxA < minB || maxB < minA)
                    return true; // séparation trouvée
            }
            return false;
        }

        /// <summary>
        /// projette les points d'un polygone sur un axe donné et retourne les valeurs minimum et maximum de la projection. Si les projections des deux polygones sur cet axe ne se chevauchent pas, cela signifie qu'il existe un axe de séparation et que les polygones ne sont pas en collision.
        /// </summary>
        /// <param name="points">Les points du polygone à projeter</param>
        /// <param name="axis">L'axe sur lequel projeter les points</param>
        /// <param name="min">La valeur minimale de la projection</param>
        /// <param name="max">La valeur maximale de la projection</param>
        private static void Project(Vector2[] points, Vector2 axis, out float min, out float max)
        {
            float dot = Vector2.Dot(points[0], axis);
            min = max = dot;

            for (int i = 1; i < points.Length; i++)
            {
                dot = Vector2.Dot(points[i], axis);
                if (dot < min) min = dot;
                if (dot > max) max = dot;
            }
        }
    }

}
