
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySoilTemperatureComp.DomainClass
                                {
                                    public class SoilTemperatureCompAuxiliaryVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _noSnowSoilSurfaceTemperature = new VarInfo();

                                        static SoilTemperatureCompAuxiliaryVarInfo()
                                        {
                                            SoilTemperatureCompAuxiliaryVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SoilTemperatureCompAuxiliary Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SoilTemperatureCompAuxiliary";}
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