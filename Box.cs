using System.Dynamic;

class Box
{
    private double width;
    private double height;
    private double length;

    public double Width
    {
        get {return width;}
        set {
            if (value <= 0)
            {
                throw new ArgumentException("Width must be bigger than zero");
            }
            else
            {
                width = value;
            }
        }
    }

    public double Height
    {
        get {return height;}
        set {
            if (value <= 0)
            {
                throw new ArgumentException("Height must be bigger than zero");
            }
            else
            {
                height = value;
            }
        }
    }

    public double Length
    {
        get {return length;}
        set {
            if (value <= 0)
            {
                throw new ArgumentException("Length must be bigger than zero");
            }
            else
            {
                length = value;
            }
        }
    }

    public Box (double width, double height, double length)
    {
        Width = width;
        Height = height;
        Length = length;
    }

    public Box (double size)
    {
        Width = size;
        Height = size;
        Length = size;
    }

    public Box (Box oldBox)
    {
        Width = oldBox.Width;
        Height = oldBox.Height;
        Length = oldBox.Length;
    }

    public double Volume()
    {
        return width * height * length;
    }

    public double Area()
    {
        return 2 * FaceArea()
             + 2 * TopArea()
             + 2 * TopArea();
    }

    private double FaceArea()
    {
        return width * height;
    }

    private double TopArea()
    {
        return width * length;
    }

    private double SideArea()
    {
        return height * length;
    }

    public Box BiggerBox()
    {
        return new Box(1.25 * Width, 1.25 * Height, 1.25 * Length);
    }

    public Box SmallerBox()
    {
        return new Box(0.75 * Width, 0.75 * Height, 0.75 * Length);
    }

    public bool Nests(Box outsideBox)
    {
        if (Width < outsideBox.Width && Height < outsideBox.Height && Length < outsideBox.Length)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}