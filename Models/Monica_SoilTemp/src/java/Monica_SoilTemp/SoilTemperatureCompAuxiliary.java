import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SoilTemperatureCompAuxiliary
{
    private double noSnowSoilSurfaceTemperature;
    
    public SoilTemperatureCompAuxiliary() { }
    
    public SoilTemperatureCompAuxiliary(SoilTemperatureCompAuxiliary toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.noSnowSoilSurfaceTemperature = toCopy.getnoSnowSoilSurfaceTemperature();
        }
    }
    public double getnoSnowSoilSurfaceTemperature()
    { return noSnowSoilSurfaceTemperature; }

    public void setnoSnowSoilSurfaceTemperature(double _noSnowSoilSurfaceTemperature)
    { this.noSnowSoilSurfaceTemperature= _noSnowSoilSurfaceTemperature; } 
    
}