using System.Collections.Generic;
public class FeatureCollection
{
    public List<Feature> Features { get; set;} = new();
    // TODO Problem 5 - ADD YOUR CODE HERE
    // Create additional classes as necessary
}

public class Feature
{
    public EarthquakeProperties Properties { get; set; } = new();
}

public class EarthquakeProperties
{
    public double Mag { get; set; }
    public string Place { get; set; }
}