library(gsubfn)

#' MONICA soil temperature model
#'
#' This function compute the MONICA soil temperature model
#' @param tmin (°C) the days min air temperature exogenous (, -50.0-70.0) 
#' @param tmax (°C) the days max air temperature exogenous (, -50.0-70.0) 
#' @param globrad (MJ/m**2/d) the days global radiation exogenous (0.0, 0.0-30.0) 
#' @param dampingFactor (dimensionless) dampingFactor constant (0.8, -) 
#' @param soilCoverage (dimensionless) soilCoverage exogenous (0.0, 0.0-) 
#' @param soilSurfaceTemperature (°C) soilSurfaceTemperature of previous day state (0.0, -) 
#' @param soilSurfaceTemperatureBelowSnow (°C) soilSurfaceTemperature below snow cover exogenous (0.0, -) 
#' @param hasSnowCover (dimensionless) is soil covered by snow exogenous (false, -) 
#' @param timeStep (dimensionless) timeStep constant (1.0, -) 
#' @param soilMoistureConst (m**3/m**3) constant soilmoisture during the model run constant (, -) 
#' @param baseTemp (°C) baseTemperature constant (9.5, -) 
#' @param initialSurfaceTemp (°C) initialSurfaceTemperature constant (10.0, -) 
#' @param densityAir (kg/m**3) DensityAir constant (1.25, -) 
#' @param specificHeatCapacityAir (J/kg/K) SpecificHeatCapacityAir constant (1005.0, -) 
#' @param densityHumus (kg/m**3) DensityHumus constant (1300.0, -) 
#' @param specificHeatCapacityHumus (J/kg/K) SpecificHeatCapacityHumus constant (1920.0, -) 
#' @param densityWater (kg/m**3) DensityWater constant (1000.0, -) 
#' @param specificHeatCapacityWater (J/kg/K) SpecificHeatCapacityWater constant (4192.0, -) 
#' @param quartzRawDensity (kg/m**3) QuartzRawDensity constant (2650.0, -) 
#' @param specificHeatCapacityQuartz (J/kg/K) SpecificHeatCapacityQuartz constant (750.0, -) 
#' @param nTau (?) NTau constant (0.65, -) 
#' @param noOfTempLayers (dimensionless) noOfTempLayers=noOfSoilLayers+2 constant (22, -) 
#' @param noOfTempLayersPlus1 (dimensionless) for matrixSecondaryDiagonal constant (23, -) 
#' @param noOfSoilLayers (dimensionless) noOfSoilLayers constant (20, -) 
#' @param layerThickness (m) layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m constant (, -) 
#' @param soilBulkDensity (kg/m**3) bulkDensity constant (, -) 
#' @param saturation (m**3/m**3) saturation constant (, -) 
#' @param soilOrganicMatter (m**3/m**3) soilOrganicMatter constant (, -) 
#' @param soilTemperature (°C) soilTemperature state (, -) 
#' @param V (°C) V state (, -) 
#' @param B (°C) B state (, -) 
#' @param volumeMatrix (°C) volumeMatrix state (, -) 
#' @param volumeMatrixOld (°C) volumeMatrixOld state (, -) 
#' @param matrixPrimaryDiagonal (°C) matrixPrimaryDiagonal state (, -) 
#' @param matrixSecondaryDiagonal (°C) matrixSecondaryDiagonal state (, -) 
#' @param heatConductivity (°C) heatConductivity state (, -) 
#' @param heatConductivityMean (°C) heatConductivityMean state (, -) 
#' @param heatCapacity (°C) heatCapacity state (, -) 
#'
#' @return
#' \describe{
#'   \item{soilSurfaceTemperature (°C)}{soilSurfaceTemperature state (-)} 
#'   \item{soilTemperature (°C)}{soilTemperature next day state (-)} 
#'   \item{V (°C)}{V state (-)} 
#'   \item{B (°C)}{B state (-)} 
#'   \item{volumeMatrix (°C)}{volumeMatrix state (-)} 
#'   \item{volumeMatrixOld (°C)}{volumeMatrixOld state (-)} 
#'   \item{matrixPrimaryDiagonal (°C)}{matrixPrimaryDiagonal state (-)} 
#'   \item{matrixSecondaryDiagonal (°C)}{matrixSecondaryDiagonal state (-)} 
#'   \item{heatConductivity (°C)}{heatConductivity state (-)} 
#'   \item{heatConductivityMean (°C)}{heatConductivityMean state (-)} 
#'   \item{heatCapacity (°C)}{heatCapacity state (-)} 
#' }
#' @export
model_soiltemperature <- function (tmin,
         tmax,
         globrad,
         dampingFactor,
         soilCoverage,
         soilSurfaceTemperature,
         soilSurfaceTemperatureBelowSnow,
         hasSnowCover,
         timeStep,
         soilMoistureConst,
         baseTemp,
         initialSurfaceTemp,
         densityAir,
         specificHeatCapacityAir,
         densityHumus,
         specificHeatCapacityHumus,
         densityWater,
         specificHeatCapacityWater,
         quartzRawDensity,
         specificHeatCapacityQuartz,
         nTau,
         noOfTempLayers,
         noOfTempLayersPlus1,
         noOfSoilLayers,
         layerThickness,
         soilBulkDensity,
         saturation,
         soilOrganicMatter,
         soilTemperature,
         V,
         B,
         volumeMatrix,
         volumeMatrixOld,
         matrixPrimaryDiagonal,
         matrixSecondaryDiagonal,
         heatConductivity,
         heatConductivityMean,
         heatCapacity){
    noSnowSoilSurfaceTemperature <- 0.0
    soilSurfaceTemperature <- model_nosnowsoilsurfacetemperature(tmin, tmax, globrad, soilCoverage, dampingFactor, soilSurfaceTemperature)
    noSnowSoilSurfaceTemperature <- soilSurfaceTemperature
    soilSurfaceTemperature <- model_withsnowsoilsurfacetemperature(noSnowSoilSurfaceTemperature, soilSurfaceTemperatureBelowSnow, hasSnowCover)
    result <-  model_soillayertemperature(noOfSoilLayers, noOfTempLayers, noOfTempLayersPlus1, soilSurfaceTemperature, timeStep, soilMoistureConst, baseTemp, initialSurfaceTemp, densityAir, specificHeatCapacityAir, densityHumus, specificHeatCapacityHumus, densityWater, specificHeatCapacityWater, quartzRawDensity, specificHeatCapacityQuartz, nTau, layerThickness, soilBulkDensity, saturation, soilOrganicMatter, soilTemperature, V, B, volumeMatrix, volumeMatrixOld, matrixPrimaryDiagonal, matrixSecondaryDiagonal, heatConductivity, heatConductivityMean, heatCapacity)
    soilTemperature <- result[[1]]
    V <- result[[2]]
    B <- result[[3]]
    volumeMatrix <- result[[4]]
    volumeMatrixOld <- result[[5]]
    matrixPrimaryDiagonal <- result[[6]]
    matrixSecondaryDiagonal <- result[[7]]
    heatConductivity <- result[[8]]
    heatConductivityMean <- result[[9]]
    heatCapacity <- result[[10]]
    return (list ("soilSurfaceTemperature" = soilSurfaceTemperature,"soilTemperature" = soilTemperature,"V" = V,"B" = B,"volumeMatrix" = volumeMatrix,"volumeMatrixOld" = volumeMatrixOld,"matrixPrimaryDiagonal" = matrixPrimaryDiagonal,"matrixSecondaryDiagonal" = matrixSecondaryDiagonal,"heatConductivity" = heatConductivity,"heatConductivityMean" = heatConductivityMean,"heatCapacity" = heatCapacity))
}

#' Initialization of the MONICA soil temperature model
#' 
#' This function initialize the MONICA soil temperature model
#' @param tmin (°C) the days min air temperature exogenous (, -50.0-70.0) 
#' @param tmax (°C) the days max air temperature exogenous (, -50.0-70.0) 
#' @param globrad (MJ/m**2/d) the days global radiation exogenous (0.0, 0.0-30.0) 
#' @param soilCoverage (dimensionless) soilCoverage exogenous (0.0, 0.0-) 
#' @param dampingFactor (dimensionless) dampingFactor constant (0.8, -) 
#' @param soilSurfaceTemperatureBelowSnow (°C) soilSurfaceTemperature below snow cover exogenous (0.0, -) 
#' @param hasSnowCover (dimensionless) is soil covered by snow exogenous (false, -) 
#' @param noOfSoilLayers (dimensionless) noOfSoilLayers constant (20, -) 
#' @param noOfTempLayers (dimensionless) noOfTempLayers=noOfSoilLayers+2 constant (22, -) 
#' @param noOfTempLayersPlus1 (dimensionless) for matrixSecondaryDiagonal constant (23, -) 
#' @param timeStep (dimensionless) timeStep constant (1.0, -) 
#' @param soilMoistureConst (m**3/m**3) constant soilmoisture during the model run constant (, -) 
#' @param baseTemp (°C) baseTemperature constant (9.5, -) 
#' @param initialSurfaceTemp (°C) initialSurfaceTemperature constant (10.0, -) 
#' @param densityAir (kg/m**3) DensityAir constant (1.25, -) 
#' @param specificHeatCapacityAir (J/kg/K) SpecificHeatCapacityAir constant (1005.0, -) 
#' @param densityHumus (kg/m**3) DensityHumus constant (1300.0, -) 
#' @param specificHeatCapacityHumus (J/kg/K) SpecificHeatCapacityHumus constant (1920.0, -) 
#' @param densityWater (kg/m**3) DensityWater constant (1000.0, -) 
#' @param specificHeatCapacityWater (J/kg/K) SpecificHeatCapacityWater constant (4192.0, -) 
#' @param quartzRawDensity (kg/m**3) QuartzRawDensity constant (2650.0, -) 
#' @param specificHeatCapacityQuartz (J/kg/K) SpecificHeatCapacityQuartz constant (750.0, -) 
#' @param nTau (?) NTau constant (0.65, -) 
#' @param layerThickness (m) layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m constant (, -) 
#' @param soilBulkDensity (kg/m**3) bulkDensity constant (, -) 
#' @param saturation (m**3/m**3) saturation constant (, -) 
#' @param soilOrganicMatter (m**3/m**3) soilOrganicMatter constant (, -) 
#'
#' @return
#' \describe{
#'   \item{soilSurfaceTemperature (°C)}{soilSurfaceTemperature state (-)}
#'   \item{soilTemperature (°C)}{soilTemperature next day state (-)}
#'   \item{V (°C)}{V state (-)}
#'   \item{B (°C)}{B state (-)}
#'   \item{volumeMatrix (°C)}{volumeMatrix state (-)}
#'   \item{volumeMatrixOld (°C)}{volumeMatrixOld state (-)}
#'   \item{matrixPrimaryDiagonal (°C)}{matrixPrimaryDiagonal state (-)}
#'   \item{matrixSecondaryDiagonal (°C)}{matrixSecondaryDiagonal state (-)}
#'   \item{heatConductivity (°C)}{heatConductivity state (-)}
#'   \item{heatConductivityMean (°C)}{heatConductivityMean state (-)}
#'   \item{heatCapacity (°C)}{heatCapacity state (-)}
#' }
#' @export
init_soiltemperature <- function (tmin,
         tmax,
         globrad,
         soilCoverage,
         dampingFactor,
         soilSurfaceTemperatureBelowSnow,
         hasSnowCover,
         noOfSoilLayers,
         noOfTempLayers,
         noOfTempLayersPlus1,
         timeStep,
         soilMoistureConst,
         baseTemp,
         initialSurfaceTemp,
         densityAir,
         specificHeatCapacityAir,
         densityHumus,
         specificHeatCapacityHumus,
         densityWater,
         specificHeatCapacityWater,
         quartzRawDensity,
         specificHeatCapacityQuartz,
         nTau,
         layerThickness,
         soilBulkDensity,
         saturation,
         soilOrganicMatter){
    soilSurfaceTemperature <- 0.0
    soilTemperature <- vector(,noOfTempLayers)
    V <- vector(,noOfTempLayers)
    B <- vector(,noOfTempLayers)
    volumeMatrix <- vector(,noOfTempLayers)
    volumeMatrixOld <- vector(,noOfTempLayers)
    matrixPrimaryDiagonal <- vector(,noOfTempLayers)
    matrixSecondaryDiagonal <- vector(,noOfTempLayersPlus1)
    heatConductivity <- vector(,noOfTempLayers)
    heatConductivityMean <- vector(,noOfTempLayers)
    heatCapacity <- vector(,noOfTempLayers)
    result <-  init_soillayertemperature(noOfSoilLayers, noOfTempLayers, noOfTempLayersPlus1, timeStep, soilMoistureConst, baseTemp, initialSurfaceTemp, densityAir, specificHeatCapacityAir, densityHumus, specificHeatCapacityHumus, densityWater, specificHeatCapacityWater, quartzRawDensity, specificHeatCapacityQuartz, nTau, layerThickness, soilBulkDensity, saturation, soilOrganicMatter)
    soilSurfaceTemperature <- result[[1]]
    soilTemperature <- result[[2]]
    V <- result[[3]]
    B <- result[[4]]
    volumeMatrix <- result[[5]]
    volumeMatrixOld <- result[[6]]
    matrixPrimaryDiagonal <- result[[7]]
    matrixSecondaryDiagonal <- result[[8]]
    heatConductivity <- result[[9]]
    heatConductivityMean <- result[[10]]
    heatCapacity <- result[[11]]
    return (list ("soilSurfaceTemperature" = soilSurfaceTemperature,"soilTemperature" = soilTemperature,"V" = V,"B" = B,"volumeMatrix" = volumeMatrix,"volumeMatrixOld" = volumeMatrixOld,"matrixPrimaryDiagonal" = matrixPrimaryDiagonal,"matrixSecondaryDiagonal" = matrixSecondaryDiagonal,"heatConductivity" = heatConductivity,"heatConductivityMean" = heatConductivityMean,"heatCapacity" = heatCapacity))
}