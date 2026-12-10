import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;
public class SoilTemperatureState
{
    private double soilSurfaceTemperature;
    private Double [] soilTemperature;
    private Double [] V;
    private Double [] B;
    private Double [] volumeMatrix;
    private Double [] volumeMatrixOld;
    private Double [] matrixPrimaryDiagonal;
    private Double [] matrixSecondaryDiagonal;
    private Double [] heatConductivity;
    private Double [] heatConductivityMean;
    private Double [] heatCapacity;
    
    public SoilTemperatureState() { }
    
    public SoilTemperatureState(SoilTemperatureState toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.soilSurfaceTemperature = toCopy.getsoilSurfaceTemperature();
            soilTemperature = new Double[toCopy.getsoilTemperature().length];
        for (int i = 0; i < toCopy.getsoilTemperature().length; i++)
        {
            soilTemperature[i] = toCopy.getsoilTemperature()[i];
        }
            V = new Double[toCopy.getV().length];
        for (int i = 0; i < toCopy.getV().length; i++)
        {
            V[i] = toCopy.getV()[i];
        }
            B = new Double[toCopy.getB().length];
        for (int i = 0; i < toCopy.getB().length; i++)
        {
            B[i] = toCopy.getB()[i];
        }
            volumeMatrix = new Double[toCopy.getvolumeMatrix().length];
        for (int i = 0; i < toCopy.getvolumeMatrix().length; i++)
        {
            volumeMatrix[i] = toCopy.getvolumeMatrix()[i];
        }
            volumeMatrixOld = new Double[toCopy.getvolumeMatrixOld().length];
        for (int i = 0; i < toCopy.getvolumeMatrixOld().length; i++)
        {
            volumeMatrixOld[i] = toCopy.getvolumeMatrixOld()[i];
        }
            matrixPrimaryDiagonal = new Double[toCopy.getmatrixPrimaryDiagonal().length];
        for (int i = 0; i < toCopy.getmatrixPrimaryDiagonal().length; i++)
        {
            matrixPrimaryDiagonal[i] = toCopy.getmatrixPrimaryDiagonal()[i];
        }
            matrixSecondaryDiagonal = new Double[toCopy.getmatrixSecondaryDiagonal().length];
        for (int i = 0; i < toCopy.getmatrixSecondaryDiagonal().length; i++)
        {
            matrixSecondaryDiagonal[i] = toCopy.getmatrixSecondaryDiagonal()[i];
        }
            heatConductivity = new Double[toCopy.getheatConductivity().length];
        for (int i = 0; i < toCopy.getheatConductivity().length; i++)
        {
            heatConductivity[i] = toCopy.getheatConductivity()[i];
        }
            heatConductivityMean = new Double[toCopy.getheatConductivityMean().length];
        for (int i = 0; i < toCopy.getheatConductivityMean().length; i++)
        {
            heatConductivityMean[i] = toCopy.getheatConductivityMean()[i];
        }
            heatCapacity = new Double[toCopy.getheatCapacity().length];
        for (int i = 0; i < toCopy.getheatCapacity().length; i++)
        {
            heatCapacity[i] = toCopy.getheatCapacity()[i];
        }
        }
    }
    public double getsoilSurfaceTemperature()
    { return soilSurfaceTemperature; }

    public void setsoilSurfaceTemperature(double _soilSurfaceTemperature)
    { this.soilSurfaceTemperature= _soilSurfaceTemperature; } 
    
    public Double [] getsoilTemperature()
    { return soilTemperature; }

    public void setsoilTemperature(Double [] _soilTemperature)
    { this.soilTemperature= _soilTemperature; } 
    
    public Double [] getV()
    { return V; }

    public void setV(Double [] _V)
    { this.V= _V; } 
    
    public Double [] getB()
    { return B; }

    public void setB(Double [] _B)
    { this.B= _B; } 
    
    public Double [] getvolumeMatrix()
    { return volumeMatrix; }

    public void setvolumeMatrix(Double [] _volumeMatrix)
    { this.volumeMatrix= _volumeMatrix; } 
    
    public Double [] getvolumeMatrixOld()
    { return volumeMatrixOld; }

    public void setvolumeMatrixOld(Double [] _volumeMatrixOld)
    { this.volumeMatrixOld= _volumeMatrixOld; } 
    
    public Double [] getmatrixPrimaryDiagonal()
    { return matrixPrimaryDiagonal; }

    public void setmatrixPrimaryDiagonal(Double [] _matrixPrimaryDiagonal)
    { this.matrixPrimaryDiagonal= _matrixPrimaryDiagonal; } 
    
    public Double [] getmatrixSecondaryDiagonal()
    { return matrixSecondaryDiagonal; }

    public void setmatrixSecondaryDiagonal(Double [] _matrixSecondaryDiagonal)
    { this.matrixSecondaryDiagonal= _matrixSecondaryDiagonal; } 
    
    public Double [] getheatConductivity()
    { return heatConductivity; }

    public void setheatConductivity(Double [] _heatConductivity)
    { this.heatConductivity= _heatConductivity; } 
    
    public Double [] getheatConductivityMean()
    { return heatConductivityMean; }

    public void setheatConductivityMean(Double [] _heatConductivityMean)
    { this.heatConductivityMean= _heatConductivityMean; } 
    
    public Double [] getheatCapacity()
    { return heatCapacity; }

    public void setheatCapacity(Double [] _heatCapacity)
    { this.heatCapacity= _heatCapacity; } 
    
}