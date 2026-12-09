using System;
using System.Collections.Generic;

public class SoilTemperatureAuxiliary 
{
    private double _noSnowSoilSurfaceTemperature;
    
    /// <summary>
    /// Constructor of the SoilTemperatureAuxiliary component")
    /// </summary>  
    public SoilTemperatureAuxiliary() { }
    
    
    public SoilTemperatureAuxiliary(SoilTemperatureAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            noSnowSoilSurfaceTemperature = toCopy.noSnowSoilSurfaceTemperature;
        }
    }
    public double noSnowSoilSurfaceTemperature
    {
        get { return this._noSnowSoilSurfaceTemperature; }
        set { this._noSnowSoilSurfaceTemperature= value; } 
    }
}