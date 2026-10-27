
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySoilTemperatureComp.DomainClass
{
    public class SoilTemperatureCompState : ICloneable, IDomainClass
    {
        private double[] _V;
        private double[] _B;
        private double[] _volumeMatrix;
        private double[] _volumeMatrixOld;
        private double[] _matrixPrimaryDiagonal;
        private double[] _matrixSecondaryDiagonal;
        private double[] _heatConductivity;
        private double[] _heatConductivityMean;
        private double[] _heatCapacity;
        private double[] _solution;
        private double[] _matrixDiagonal;
        private double[] _matrixLowerTriangle;
        private double[] _heatFlow;
        private double _soilSurfaceTemperature;
        private double[] _soilTemperature = new double[22];
        private ParametersIO _parametersIO;

        public SoilTemperatureCompState()
        {
            _parametersIO = new ParametersIO(this);
        }

        public SoilTemperatureCompState(SoilTemperatureCompState toCopy, bool copyAll) // copy constructor 
        {
            if (copyAll)
            {
                        V = new double[toCopy.V.Length];
        for (int i = 0; i < toCopy.V.Length; i++)
            { V[i] = toCopy.V[i]; }
    
                        B = new double[toCopy.B.Length];
        for (int i = 0; i < toCopy.B.Length; i++)
            { B[i] = toCopy.B[i]; }
    
                        volumeMatrix = new double[toCopy.volumeMatrix.Length];
        for (int i = 0; i < toCopy.volumeMatrix.Length; i++)
            { volumeMatrix[i] = toCopy.volumeMatrix[i]; }
    
                        volumeMatrixOld = new double[toCopy.volumeMatrixOld.Length];
        for (int i = 0; i < toCopy.volumeMatrixOld.Length; i++)
            { volumeMatrixOld[i] = toCopy.volumeMatrixOld[i]; }
    
                        matrixPrimaryDiagonal = new double[toCopy.matrixPrimaryDiagonal.Length];
        for (int i = 0; i < toCopy.matrixPrimaryDiagonal.Length; i++)
            { matrixPrimaryDiagonal[i] = toCopy.matrixPrimaryDiagonal[i]; }
    
                        matrixSecondaryDiagonal = new double[toCopy.matrixSecondaryDiagonal.Length];
        for (int i = 0; i < toCopy.matrixSecondaryDiagonal.Length; i++)
            { matrixSecondaryDiagonal[i] = toCopy.matrixSecondaryDiagonal[i]; }
    
                        heatConductivity = new double[toCopy.heatConductivity.Length];
        for (int i = 0; i < toCopy.heatConductivity.Length; i++)
            { heatConductivity[i] = toCopy.heatConductivity[i]; }
    
                        heatConductivityMean = new double[toCopy.heatConductivityMean.Length];
        for (int i = 0; i < toCopy.heatConductivityMean.Length; i++)
            { heatConductivityMean[i] = toCopy.heatConductivityMean[i]; }
    
                        heatCapacity = new double[toCopy.heatCapacity.Length];
        for (int i = 0; i < toCopy.heatCapacity.Length; i++)
            { heatCapacity[i] = toCopy.heatCapacity[i]; }
    
                        solution = new double[toCopy.solution.Length];
        for (int i = 0; i < toCopy.solution.Length; i++)
            { solution[i] = toCopy.solution[i]; }
    
                        matrixDiagonal = new double[toCopy.matrixDiagonal.Length];
        for (int i = 0; i < toCopy.matrixDiagonal.Length; i++)
            { matrixDiagonal[i] = toCopy.matrixDiagonal[i]; }
    
                        matrixLowerTriangle = new double[toCopy.matrixLowerTriangle.Length];
        for (int i = 0; i < toCopy.matrixLowerTriangle.Length; i++)
            { matrixLowerTriangle[i] = toCopy.matrixLowerTriangle[i]; }
    
                        heatFlow = new double[toCopy.heatFlow.Length];
        for (int i = 0; i < toCopy.heatFlow.Length; i++)
            { heatFlow[i] = toCopy.heatFlow[i]; }
    
                        soilSurfaceTemperature = toCopy.soilSurfaceTemperature;
                        soilTemperature = new double[22];
        for (int i = 0; i < 22; i++)
            { soilTemperature[i] = toCopy.soilTemperature[i]; }
    
                    }
                }

                public double[] V
    {
        get { return this._V; }
        set { this._V= value; } 
    }
                public double[] B
    {
        get { return this._B; }
        set { this._B= value; } 
    }
                public double[] volumeMatrix
    {
        get { return this._volumeMatrix; }
        set { this._volumeMatrix= value; } 
    }
                public double[] volumeMatrixOld
    {
        get { return this._volumeMatrixOld; }
        set { this._volumeMatrixOld= value; } 
    }
                public double[] matrixPrimaryDiagonal
    {
        get { return this._matrixPrimaryDiagonal; }
        set { this._matrixPrimaryDiagonal= value; } 
    }
                public double[] matrixSecondaryDiagonal
    {
        get { return this._matrixSecondaryDiagonal; }
        set { this._matrixSecondaryDiagonal= value; } 
    }
                public double[] heatConductivity
    {
        get { return this._heatConductivity; }
        set { this._heatConductivity= value; } 
    }
                public double[] heatConductivityMean
    {
        get { return this._heatConductivityMean; }
        set { this._heatConductivityMean= value; } 
    }
                public double[] heatCapacity
    {
        get { return this._heatCapacity; }
        set { this._heatCapacity= value; } 
    }
                public double[] solution
    {
        get { return this._solution; }
        set { this._solution= value; } 
    }
                public double[] matrixDiagonal
    {
        get { return this._matrixDiagonal; }
        set { this._matrixDiagonal= value; } 
    }
                public double[] matrixLowerTriangle
    {
        get { return this._matrixLowerTriangle; }
        set { this._matrixLowerTriangle= value; } 
    }
                public double[] heatFlow
    {
        get { return this._heatFlow; }
        set { this._heatFlow= value; } 
    }
                public double soilSurfaceTemperature
    {
        get { return this._soilSurfaceTemperature; }
        set { this._soilSurfaceTemperature= value; } 
    }
                public double[] soilTemperature
    {
        get { return this._soilTemperature; }
        set { this._soilTemperature= value; } 
    }

                public string Description
                {
                    get { return "SoilTemperatureCompState of the component";}
                }

                public string URL
                {
                    get { return "http://" ;}
                }

                public virtual IDictionary<string, PropertyInfo> PropertiesDescription
                {
                    get { return _parametersIO.GetCachedProperties(typeof(IDomainClass));}
                }

                public virtual Boolean ClearValues()
                {
                     _V = new double[noOfTempLayers];
                     _B = new double[noOfTempLayers];
                     _volumeMatrix = new double[noOfTempLayers];
                     _volumeMatrixOld = new double[noOfTempLayers];
                     _matrixPrimaryDiagonal = new double[noOfTempLayers];
                     _matrixSecondaryDiagonal = new double[noOfTempLayersPlus1];
                     _heatConductivity = new double[noOfTempLayers];
                     _heatConductivityMean = new double[noOfTempLayers];
                     _heatCapacity = new double[noOfTempLayers];
                     _solution = new double[noOfTempLayers];
                     _matrixDiagonal = new double[noOfTempLayers];
                     _matrixLowerTriangle = new double[noOfTempLayers];
                     _heatFlow = new double[noOfTempLayers];
                     _soilSurfaceTemperature = default(double);
                     _soilTemperature = new double[22];
                    return true;
                }

                public virtual Object Clone()
                {
                    IDomainClass myclass = (IDomainClass) this.MemberwiseClone();
                    _parametersIO.PopulateClonedCopy(myclass);
                    return myclass;
                }
            }
        }