using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// auxiliary variables class of the SoilTemperatureComp component
/// </summary>
public class SoilTemperatureCompAuxiliary
{
    private double _noSnowSoilSurfaceTemperature;

    /// <summary>
    /// Constructor SoilTemperatureCompAuxiliary domain class
    /// </summary>
    public SoilTemperatureCompAuxiliary() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SoilTemperatureCompAuxiliary(SoilTemperatureCompAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            noSnowSoilSurfaceTemperature = toCopy.noSnowSoilSurfaceTemperature;
        }
    }

    /// <summary>
    /// Gets and sets the soilSurfaceTemperature without snow
    /// </summary>
    [Description("soilSurfaceTemperature without snow")] 
    [Units("°C")] 
    public double noSnowSoilSurfaceTemperature
    {
        get { return this._noSnowSoilSurfaceTemperature; }
        set { this._noSnowSoilSurfaceTemperature= value; } 
    }

}