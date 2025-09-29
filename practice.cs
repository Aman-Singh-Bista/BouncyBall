using System;
public class Animal;
    private string species;
    private inter lifespan;
    private string habitat;
    private double weight;
//gets and sets
public string Species
{
    get { return this.species; }
    set{ this.Species = value; }
    
}
//constructor

public class Animal(string Species, int lifespan, string habitat, double weight)
{
    this.Species = aSpecies;
    this.lifespan = aLifespan;
    this.habitat = ahabitat;
    this.weight = weight;



}
public override string ToString()
    {
    return
}
public class Dog : Animal {
    private string breed;
    private bool isWorkingDog;
}
public abstract class Shape { }
public abstract class TwoDShape : Shape
{
    public abstract double GetArea();

}
public class Rectangke : TwoDShape
{
    private double length = 0.0;
    private double width = 0.0;
    public double Length
    {
        get { return length; }
        set { length = value; }
    }
    public double Width
    {
        get { return width; }
        set { width = value; }

    }
    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;

    }
    public override double (double length, double width){
        this.length = length;
        this.width - width;
    }
    public override double GetArea() {
        return length * width;
    }
}