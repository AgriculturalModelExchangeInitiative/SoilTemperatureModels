using System;
using System.Collections.Generic;

public class SoilTemperatureCompAuxiliary 
{
    private double _noSnowSoilSurfaceTemperature;
    
    /// <summary>
    /// Constructor of the SoilTemperatureCompAuxiliary component")
    /// </summary>  
    public SoilTemperatureCompAuxiliary() { }
    
    
    public SoilTemperatureCompAuxiliary(SoilTemperatureCompAuxiliary toCopy, bool copyAll) // copy constructor 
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