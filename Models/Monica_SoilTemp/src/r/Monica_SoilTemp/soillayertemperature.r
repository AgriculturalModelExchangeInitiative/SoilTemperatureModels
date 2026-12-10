library(gsubfn)

#' Initialization of the Model of the soil layer temperatures
#' 
#' This function initialize the Model of the soil layer temperatures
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
init_soillayertemperature <- function (noOfSoilLayers,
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
    soilTemperature <-  rep(0.0,noOfTempLayers)
    V <-  rep(0.0,noOfTempLayers)
    B <-  rep(0.0,noOfTempLayers)
    volumeMatrix <-  rep(0.0,noOfTempLayers)
    volumeMatrixOld <-  rep(0.0,noOfTempLayers)
    matrixPrimaryDiagonal <-  rep(0.0,noOfTempLayers)
    matrixSecondaryDiagonal <-  rep(0.0,noOfTempLayersPlus1)
    heatConductivity <-  rep(0.0,noOfTempLayers)
    heatConductivityMean <-  rep(0.0,noOfTempLayers)
    heatCapacity <-  rep(0.0,noOfTempLayers)
    groundLayer <- 0
    bottomLayer <- 0
    lti_1 <- 0.0
    lti <- 0.0
    ts <- 0.0
    dw <- 0.0
    cw <- 0.0
    dq <- 0.0
    cq <- 0.0
    da <- 0.0
    ca <- 0.0
    dh <- 0.0
    ch <- 0.0
    sbdi <- 0.0
    smi <- 0.0
    sati <- 0.0
    somi <- 0.0
    hci_1 <- 0.0
    hci <- 0.0
    lt <- vector(,noOfTempLayers)
    i <- 0
    for( i in seq(0, noOfSoilLayers-1, 1)){
        soilTemperature[i+1] <- (1.0 - (as.double(i) / noOfSoilLayers)) * initialSurfaceTemp + (as.double(i) / noOfSoilLayers * baseTemp)
    }
    groundLayer <- noOfTempLayers - 2
    bottomLayer <- noOfTempLayers - 1
    for( i in seq(0, noOfTempLayers-1, 1)){
        lt[i+1] <- layerThickness[i+1]
    }
    lt[groundLayer+1] <- 2.0 * lt[(groundLayer - 1)+1]
    lt[bottomLayer+1] <- 1.0
    soilTemperature[groundLayer+1] <- (soilTemperature[groundLayer - 1+1] + baseTemp) * 0.5
    soilTemperature[bottomLayer+1] <- baseTemp
    V[1] <- lt[1]
    B[1] <- 2.0 / lt[1]
    for( i in seq(1, noOfTempLayers-1, 1)){
        lti_1 <- lt[i - 1+1]
        lti <- lt[i+1]
        B[i+1] <- 2.0 / (lti + lti_1)
        V[i+1] <- lti * nTau
    }
    ts <- timeStep
    dw <- densityWater
    cw <- specificHeatCapacityWater
    dq <- quartzRawDensity
    cq <- specificHeatCapacityQuartz
    da <- densityAir
    ca <- specificHeatCapacityAir
    dh <- densityHumus
    ch <- specificHeatCapacityHumus
    for( i in seq(0, noOfSoilLayers-1, 1)){
        sbdi <- soilBulkDensity[i+1]
        smi <- soilMoistureConst[i+1]
        heatConductivity[i+1] <- (3.0 * (sbdi / 1000.0) - 1.7) * 0.001 / (1.0 + ((11.5 - (5.0 * (sbdi / 1000.0))) * exp(-50.0 * (smi / (sbdi / 1000.0)) ^ 1.5))) * 86400.0 * ts * 100.0 * 4.184
        sati <- saturation[i+1]
        somi <- soilOrganicMatter[i+1] / da * sbdi
        heatCapacity[i+1] <- smi * dw * cw + ((sati - smi) * da * ca) + (somi * dh * ch) + ((1.0 - sati - somi) * dq * cq)
    }
    heatCapacity[groundLayer+1] <- heatCapacity[groundLayer - 1+1]
    heatCapacity[bottomLayer+1] <- heatCapacity[groundLayer+1]
    heatConductivity[groundLayer+1] <- heatConductivity[groundLayer - 1+1]
    heatConductivity[bottomLayer+1] <- heatConductivity[groundLayer+1]
    soilSurfaceTemperature <- initialSurfaceTemp
    heatConductivityMean[1] <- heatConductivity[1]
    for( i in seq(1, noOfTempLayers-1, 1)){
        lti_1 <- lt[i - 1+1]
        lti <- lt[i+1]
        hci_1 <- heatConductivity[i - 1+1]
        hci <- heatConductivity[i+1]
        heatConductivityMean[i+1] <- (lti_1 * hci_1 + (lti * hci)) / (lti + lti_1)
    }
    for( i in seq(0, noOfTempLayers-1, 1)){
        volumeMatrix[i+1] <- V[i+1] * heatCapacity[i+1]
        volumeMatrixOld[i+1] <- volumeMatrix[i+1]
        matrixSecondaryDiagonal[i+1] <- -B[i+1] * heatConductivityMean[i+1]
    }
    matrixSecondaryDiagonal[bottomLayer + 1+1] <- 0.0
    for( i in seq(0, noOfTempLayers-1, 1)){
        matrixPrimaryDiagonal[i+1] <- volumeMatrix[i+1] - matrixSecondaryDiagonal[i+1] - matrixSecondaryDiagonal[i + 1+1]
    }
    return (list ("soilSurfaceTemperature" = soilSurfaceTemperature,"soilTemperature" = soilTemperature,"V" = V,"B" = B,"volumeMatrix" = volumeMatrix,"volumeMatrixOld" = volumeMatrixOld,"matrixPrimaryDiagonal" = matrixPrimaryDiagonal,"matrixSecondaryDiagonal" = matrixSecondaryDiagonal,"heatConductivity" = heatConductivity,"heatConductivityMean" = heatConductivityMean,"heatCapacity" = heatCapacity))
}

#' Model of the soil layer temperatures
#'
#' This function compute the Model of the soil layer temperatures
#' @param noOfSoilLayers (dimensionless) noOfSoilLayers constant (20, -) 
#' @param noOfTempLayers (dimensionless) noOfTempLayers=noOfSoilLayers+2 constant (22, -) 
#' @param noOfTempLayersPlus1 (dimensionless) for matrixSecondaryDiagonal constant (23, -) 
#' @param soilSurfaceTemperature (°C) current soilSurfaceTemperature state (0.0, -50.0-80.0) 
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
model_soillayertemperature <- function (noOfSoilLayers,
         noOfTempLayers,
         noOfTempLayersPlus1,
         soilSurfaceTemperature,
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
    groundLayer <- 0
    bottomLayer <- 0
    i <- 0
    j <- 0
    j_1 <- 0
    solution <- vector(,noOfTempLayers)
    matrixDiagonal <- vector(,noOfTempLayers)
    matrixLowerTriangle <- vector(,noOfTempLayers)
    heatFlow <- vector(,noOfTempLayers)
    groundLayer <- noOfTempLayers - 2
    bottomLayer <- noOfTempLayers - 1
    for( i in seq(0, noOfTempLayers-1, 1)){
        heatFlow[i+1] <- 0.0
        matrixLowerTriangle[i+1] <- 0.0
    }
    heatFlow[1] <- soilSurfaceTemperature * B[1] * heatConductivityMean[1]
    for( i in seq(0, noOfTempLayers-1, 1)){
        solution[i+1] <- (volumeMatrixOld[i+1] + ((volumeMatrix[i+1] - volumeMatrixOld[i+1]) / layerThickness[i+1])) * soilTemperature[i+1] + heatFlow[i+1]
    }
    matrixDiagonal[1] <- matrixPrimaryDiagonal[1]
    for( i in seq(1, noOfTempLayers-1, 1)){
        matrixLowerTriangle[i+1] <- matrixSecondaryDiagonal[i+1] / matrixDiagonal[(i - 1)+1]
        matrixDiagonal[i+1] <- matrixPrimaryDiagonal[i+1] - (matrixLowerTriangle[i+1] * matrixSecondaryDiagonal[i+1])
    }
    for( i in seq(1, noOfTempLayers-1, 1)){
        solution[i+1] <- solution[i+1] - (matrixLowerTriangle[i+1] * solution[(i - 1)+1])
    }
    solution[bottomLayer+1] <- solution[bottomLayer+1] / matrixDiagonal[bottomLayer+1]
    for( i in seq(0, bottomLayer-1, 1)){
        j <- bottomLayer - 1 - i
        j_1 <- j + 1
        solution[j+1] <- solution[j+1] / matrixDiagonal[j+1] - (matrixLowerTriangle[j_1+1] * solution[j_1+1])
    }
    for( i in seq(0, noOfTempLayers-1, 1)){
        soilTemperature[i+1] <- solution[i+1]
    }
    for( i in seq(0, noOfSoilLayers-1, 1)){
        volumeMatrixOld[i+1] <- volumeMatrix[i+1]
    }
    volumeMatrixOld[groundLayer+1] <- volumeMatrix[groundLayer+1]
    volumeMatrixOld[bottomLayer+1] <- volumeMatrix[bottomLayer+1]
    return (list ("soilTemperature" = soilTemperature,"V" = V,"B" = B,"volumeMatrix" = volumeMatrix,"volumeMatrixOld" = volumeMatrixOld,"matrixPrimaryDiagonal" = matrixPrimaryDiagonal,"matrixSecondaryDiagonal" = matrixSecondaryDiagonal,"heatConductivity" = heatConductivity,"heatConductivityMean" = heatConductivityMean,"heatCapacity" = heatCapacity))
}