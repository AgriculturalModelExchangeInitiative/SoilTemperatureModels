
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySoilTemperature.DomainClass
                                {
                                    public class SoilTemperatureAuxiliaryVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _noSnowSoilSurfaceTemperature = new VarInfo();

                                        static SoilTemperatureAuxiliaryVarInfo()
                                        {
                                            SoilTemperatureAuxiliaryVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SoilTemperatureAuxiliary Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SoilTemperatureAuxiliary";}
                                        }

                                        public static  VarInfo noSnowSoilSurfaceTemperature
                                        {
                                            get { return _noSnowSoilSurfaceTemperature;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _noSnowSoilSurfaceTemperature.Name = "noSnowSoilSurfaceTemperature";
                                            _noSnowSoilSurfaceTemperature.Description = "soilSurfaceTemperature without snow";
                                            _noSnowSoilSurfaceTemperature.MaxValue = -1D;
                                            _noSnowSoilSurfaceTemperature.MinValue = -1D;
                                            _noSnowSoilSurfaceTemperature.DefaultValue = 0.0;
                                            _noSnowSoilSurfaceTemperature.Units = "°C";
                                            _noSnowSoilSurfaceTemperature.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }