namespace tetris
{
    public class Jblock : Block
    {
        protected readonly position[][] tiles = new position[][] {
            new position[] {new(0, 0), new(1, 0), new(1, 1), new(1, 2)},
            new position[] {new(0, 1), new(0, 2), new(1, 1), new(2, 1)},
            new position[] {new(1, 0), new(1, 1), new(1, 2), new(2, 2)},
            new position[] {new(0, 1), new(1, 1), new(2, 1), new(2, 0)}
        };

        public override int Id => 2;
        protected override position StartOffset => new position(0, 3);
        protected override position[][] Tiles => tiles;
    }
}
