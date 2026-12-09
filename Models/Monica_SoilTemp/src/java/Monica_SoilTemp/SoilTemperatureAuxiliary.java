import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SoilTemperatureAuxiliary
{
    private double noSnowSoilSurfaceTemperature;
    
    public SoilTemperatureAuxiliary() { }
    
    public SoilTemperatureAuxiliary(SoilTemperatureAuxiliary toCopy, boolean copyAll) // copy constructor 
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