
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySoilTemperature.DomainClass
                                {
                                    public class SoilTemperatureStateVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _soilSurfaceTemperature = new VarInfo();
                                        static VarInfo _soilTemperature = new VarInfo();
                                        static VarInfo _V = new VarInfo();
                                        static VarInfo _B = new VarInfo();
                                        static VarInfo _volumeMatrix = new VarInfo();
                                        static VarInfo _volumeMatrixOld = new VarInfo();
                                        static VarInfo _matrixPrimaryDiagonal = new VarInfo();
                                        static VarInfo _matrixSecondaryDiagonal = new VarInfo();
                                        static VarInfo _heatConductivity = new VarInfo();
                                        static VarInfo _heatConductivityMean = new VarInfo();
                                        static VarInfo _heatCapacity = new VarInfo();

                                        static SoilTemperatureStateVarInfo()
                                        {
                                            SoilTemperatureStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SoilTemperatureState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SoilTemperatureState";}
                                        }

                                        public static  VarInfo soilSurfaceTemperature
                                        {
                                            get { return _soilSurfaceTemperature;}
                                        }

                                        public static  VarInfo soilTemperature
                                        {
                                            get { return _soilTemperature;}
                                        }

                                        public static  VarInfo V
                                        {
                                            get { return _V;}
                                        }

                                        public static  VarInfo B
                                        {
                                            get { return _B;}
                                        }

                                        public static  VarInfo volumeMatrix
                                        {
                                            get { return _volumeMatrix;}
                                        }

                                        public static  VarInfo volumeMatrixOld
                                        {
                                            get { return _volumeMatrixOld;}
                                        }

                                        public static  VarInfo matrixPrimaryDiagonal
                                        {
                                            get { return _matrixPrimaryDiagonal;}
                                        }

                                        public static  VarInfo matrixSecondaryDiagonal
                                        {
                                            get { return _matrixSecondaryDiagonal;}
                                        }

                                        public static  VarInfo heatConductivity
                                        {
                                            get { return _heatConductivity;}
                                        }

                                        public static  VarInfo heatConductivityMean
                                        {
                                            get { return _heatConductivityMean;}
                                        }

                                        public static  VarInfo heatCapacity
                                        {
                                            get { return _heatCapacity;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _soilSurfaceTemperature.Name = "soilSurfaceTemperature";
                                            _soilSurfaceTemperature.Description = "soilSurfaceTemperature of previous day";
                                            _soilSurfaceTemperature.MaxValue = -1D;
                                            _soilSurfaceTemperature.MinValue = -1D;
                                            _soilSurfaceTemperature.DefaultValue = 0.0;
                                            _soilSurfaceTemperature.Units = "°C";
                                            _soilSurfaceTemperature.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _soilTemperature.Name = "soilTemperature";
                                            _soilTemperature.Description = "soilTemperature";
                                            _soilTemperature.MaxValue = -1D;
                                            _soilTemperature.MinValue = -1D;
                                            _soilTemperature.DefaultValue = -1D;
                                            _soilTemperature.Units = "°C";
                                            _soilTemperature.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _V.Name = "V";
                                            _V.Description = "V";
                                            _V.MaxValue = -1D;
                                            _V.MinValue = -1D;
                                            _V.DefaultValue = -1D;
                                            _V.Units = "°C";
                                            _V.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _B.Name = "B";
                                            _B.Description = "B";
                                            _B.MaxValue = -1D;
                                            _B.MinValue = -1D;
                                            _B.DefaultValue = -1D;
                                            _B.Units = "°C";
                                            _B.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _volumeMatrix.Name = "volumeMatrix";
                                            _volumeMatrix.Description = "volumeMatrix";
                                            _volumeMatrix.MaxValue = -1D;
                                            _volumeMatrix.MinValue = -1D;
                                            _volumeMatrix.DefaultValue = -1D;
                                            _volumeMatrix.Units = "°C";
                                            _volumeMatrix.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _volumeMatrixOld.Name = "volumeMatrixOld";
                                            _volumeMatrixOld.Description = "volumeMatrixOld";
                                            _volumeMatrixOld.MaxValue = -1D;
                                            _volumeMatrixOld.MinValue = -1D;
                                            _volumeMatrixOld.DefaultValue = -1D;
                                            _volumeMatrixOld.Units = "°C";
                                            _volumeMatrixOld.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _matrixPrimaryDiagonal.Name = "matrixPrimaryDiagonal";
                                            _matrixPrimaryDiagonal.Description = "matrixPrimaryDiagonal";
                                            _matrixPrimaryDiagonal.MaxValue = -1D;
                                            _matrixPrimaryDiagonal.MinValue = -1D;
                                            _matrixPrimaryDiagonal.DefaultValue = -1D;
                                            _matrixPrimaryDiagonal.Units = "°C";
                                            _matrixPrimaryDiagonal.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _matrixSecondaryDiagonal.Name = "matrixSecondaryDiagonal";
                                            _matrixSecondaryDiagonal.Description = "matrixSecondaryDiagonal";
                                            _matrixSecondaryDiagonal.MaxValue = -1D;
                                            _matrixSecondaryDiagonal.MinValue = -1D;
                                            _matrixSecondaryDiagonal.DefaultValue = -1D;
                                            _matrixSecondaryDiagonal.Units = "°C";
                                            _matrixSecondaryDiagonal.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _heatConductivity.Name = "heatConductivity";
                                            _heatConductivity.Description = "heatConductivity";
                                            _heatConductivity.MaxValue = -1D;
                                            _heatConductivity.MinValue = -1D;
                                            _heatConductivity.DefaultValue = -1D;
                                            _heatConductivity.Units = "°C";
                                            _heatConductivity.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _heatConductivityMean.Name = "heatConductivityMean";
                                            _heatConductivityMean.Description = "heatConductivityMean";
                                            _heatConductivityMean.MaxValue = -1D;
                                            _heatConductivityMean.MinValue = -1D;
                                            _heatConductivityMean.DefaultValue = -1D;
                                            _heatConductivityMean.Units = "°C";
                                            _heatConductivityMean.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                            _heatCapacity.Name = "heatCapacity";
                                            _heatCapacity.Description = "heatCapacity";
                                            _heatCapacity.MaxValue = -1D;
                                            _heatCapacity.MinValue = -1D;
                                            _heatCapacity.DefaultValue = -1D;
                                            _heatCapacity.Units = "°C";
                                            _heatCapacity.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                        }

                                    }
                                }