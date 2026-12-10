MODULE Soillayertemperaturemod
    USE list_sub
    IMPLICIT NONE
CONTAINS

    SUBROUTINE init_soillayertemperature(noOfSoilLayers, &
        noOfTempLayers, &
        noOfTempLayersPlus1, &
        timeStep, &
        soilMoistureConst, &
        baseTemp, &
        initialSurfaceTemp, &
        densityAir, &
        specificHeatCapacityAir, &
        densityHumus, &
        specificHeatCapacityHumus, &
        densityWater, &
        specificHeatCapacityWater, &
        quartzRawDensity, &
        specificHeatCapacityQuartz, &
        nTau, &
        layerThickness, &
        soilBulkDensity, &
        saturation, &
        soilOrganicMatter, &
        soilSurfaceTemperature, &
        soilTemperature, &
        V, &
        B, &
        volumeMatrix, &
        volumeMatrixOld, &
        matrixPrimaryDiagonal, &
        matrixSecondaryDiagonal, &
        heatConductivity, &
        heatConductivityMean, &
        heatCapacity)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        INTEGER, INTENT(IN) :: noOfSoilLayers
        INTEGER, INTENT(IN) :: noOfTempLayers
        INTEGER, INTENT(IN) :: noOfTempLayersPlus1
        REAL, INTENT(IN) :: timeStep
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: soilMoistureConst
        REAL, INTENT(IN) :: baseTemp
        REAL, INTENT(IN) :: initialSurfaceTemp
        REAL, INTENT(IN) :: densityAir
        REAL, INTENT(IN) :: specificHeatCapacityAir
        REAL, INTENT(IN) :: densityHumus
        REAL, INTENT(IN) :: specificHeatCapacityHumus
        REAL, INTENT(IN) :: densityWater
        REAL, INTENT(IN) :: specificHeatCapacityWater
        REAL, INTENT(IN) :: quartzRawDensity
        REAL, INTENT(IN) :: specificHeatCapacityQuartz
        REAL, INTENT(IN) :: nTau
        REAL , DIMENSION(noOfTempLayers ), INTENT(IN) :: layerThickness
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: soilBulkDensity
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: saturation
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: soilOrganicMatter
        REAL, INTENT(OUT) :: soilSurfaceTemperature
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: soilTemperature
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: V
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: B
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: volumeMatrix
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: volumeMatrixOld
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) ::  &
                matrixPrimaryDiagonal
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) ::  &
                matrixSecondaryDiagonal
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: heatConductivity
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) ::  &
                heatConductivityMean
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(OUT) :: heatCapacity
        INTEGER:: groundLayer
        INTEGER:: bottomLayer
        REAL:: lti_1
        REAL:: lti
        REAL:: ts
        REAL:: dw
        REAL:: cw
        REAL:: dq
        REAL:: cq
        REAL:: da
        REAL:: ca
        REAL:: dh
        REAL:: ch
        REAL:: sbdi
        REAL:: smi
        REAL:: sati
        REAL:: somi
        REAL:: hci_1
        REAL:: hci
        REAL , DIMENSION(: ), ALLOCATABLE :: lt
        INTEGER:: i
        soilSurfaceTemperature = 0.0
        ALLOCATE(soilTemperature(noOfTempLayers))
        ALLOCATE(V(noOfTempLayers))
        ALLOCATE(B(noOfTempLayers))
        ALLOCATE(volumeMatrix(noOfTempLayers))
        ALLOCATE(volumeMatrixOld(noOfTempLayers))
        ALLOCATE(matrixPrimaryDiagonal(noOfTempLayers))
        ALLOCATE(matrixSecondaryDiagonal(noOfTempLayersPlus1))
        ALLOCATE(heatConductivity(noOfTempLayers))
        ALLOCATE(heatConductivityMean(noOfTempLayers))
        ALLOCATE(heatCapacity(noOfTempLayers))
        ALLOCATE(lt(noOfTempLayers))
        ALLOCATE(soilTemperature(noOfTempLayers))
        soilTemperature = 0.0
        ALLOCATE(V(noOfTempLayers))
        V = 0.0
        ALLOCATE(B(noOfTempLayers))
        B = 0.0
        ALLOCATE(volumeMatrix(noOfTempLayers))
        volumeMatrix = 0.0
        ALLOCATE(volumeMatrixOld(noOfTempLayers))
        volumeMatrixOld = 0.0
        ALLOCATE(matrixPrimaryDiagonal(noOfTempLayers))
        matrixPrimaryDiagonal = 0.0
        ALLOCATE(matrixSecondaryDiagonal(noOfTempLayersPlus1))
        matrixSecondaryDiagonal = 0.0
        ALLOCATE(heatConductivity(noOfTempLayers))
        heatConductivity = 0.0
        ALLOCATE(heatConductivityMean(noOfTempLayers))
        heatConductivityMean = 0.0
        ALLOCATE(heatCapacity(noOfTempLayers))
        heatCapacity = 0.0
        DO i = 0 , noOfSoilLayers-1, 1
            soilTemperature(i+1) = (1.0 - (REAL(i) / noOfSoilLayers)) *  &
                    initialSurfaceTemp + (REAL(i) / noOfSoilLayers * baseTemp)
        END DO
        groundLayer = noOfTempLayers - 2
        bottomLayer = noOfTempLayers - 1
        DO i = 0 , noOfTempLayers-1, 1
            lt(i+1) = layerThickness(i+1)
        END DO
        lt(groundLayer+1) = 2.0 * lt((groundLayer - 1)+1)
        lt(bottomLayer+1) = 1.0
        soilTemperature(groundLayer+1) = (soilTemperature(groundLayer - 1+1)  &
                + baseTemp) * 0.5
        soilTemperature(bottomLayer+1) = baseTemp
        V(1) = lt(1)
        B(1) = 2.0 / lt(1)
        DO i = 1 , noOfTempLayers-1, 1
            lti_1 = lt(i - 1+1)
            lti = lt(i+1)
            B(i+1) = 2.0 / (lti + lti_1)
            V(i+1) = lti * nTau
        END DO
        ts = timeStep
        dw = densityWater
        cw = specificHeatCapacityWater
        dq = quartzRawDensity
        cq = specificHeatCapacityQuartz
        da = densityAir
        ca = specificHeatCapacityAir
        dh = densityHumus
        ch = specificHeatCapacityHumus
        DO i = 0 , noOfSoilLayers-1, 1
            sbdi = soilBulkDensity(i+1)
            smi = soilMoistureConst(i+1)
            heatConductivity(i+1) = (3.0 * (sbdi / 1000.0) - 1.7) * 0.001 / (1.0  &
                    + ((11.5 - (5.0 * (sbdi / 1000.0))) * EXP((-50.0) *  ((smi / (sbdi /  &
                    1000.0)) ** 1.5)))) * 86400.0 * ts * 100.0 * 4.184
            sati = saturation(i+1)
            somi = soilOrganicMatter(i+1) / da * sbdi
            heatCapacity(i+1) = smi * dw * cw + ((sati - smi) * da * ca) + (somi  &
                    * dh * ch) + ((1.0 - sati - somi) * dq * cq)
        END DO
        heatCapacity(groundLayer+1) = heatCapacity(groundLayer - 1+1)
        heatCapacity(bottomLayer+1) = heatCapacity(groundLayer+1)
        heatConductivity(groundLayer+1) = heatConductivity(groundLayer - 1+1)
        heatConductivity(bottomLayer+1) = heatConductivity(groundLayer+1)
        soilSurfaceTemperature = initialSurfaceTemp
        heatConductivityMean(1) = heatConductivity(1)
        DO i = 1 , noOfTempLayers-1, 1
            lti_1 = lt(i - 1+1)
            lti = lt(i+1)
            hci_1 = heatConductivity(i - 1+1)
            hci = heatConductivity(i+1)
            heatConductivityMean(i+1) = (lti_1 * hci_1 + (lti * hci)) / (lti +  &
                    lti_1)
        END DO
        DO i = 0 , noOfTempLayers-1, 1
            volumeMatrix(i+1) = V(i+1) * heatCapacity(i+1)
            volumeMatrixOld(i+1) = volumeMatrix(i+1)
            matrixSecondaryDiagonal(i+1) = (-B(i+1)) * heatConductivityMean(i+1)
        END DO
        matrixSecondaryDiagonal(bottomLayer + 1+1) = 0.0
        DO i = 0 , noOfTempLayers-1, 1
            matrixPrimaryDiagonal(i+1) = volumeMatrix(i+1) -  &
                    matrixSecondaryDiagonal(i+1) - matrixSecondaryDiagonal(i + 1+1)
        END DO
    END SUBROUTINE init_soillayertemperature

    SUBROUTINE model_soillayertemperature(noOfSoilLayers, &
        noOfTempLayers, &
        noOfTempLayersPlus1, &
        soilSurfaceTemperature, &
        timeStep, &
        soilMoistureConst, &
        baseTemp, &
        initialSurfaceTemp, &
        densityAir, &
        specificHeatCapacityAir, &
        densityHumus, &
        specificHeatCapacityHumus, &
        densityWater, &
        specificHeatCapacityWater, &
        quartzRawDensity, &
        specificHeatCapacityQuartz, &
        nTau, &
        layerThickness, &
        soilBulkDensity, &
        saturation, &
        soilOrganicMatter, &
        soilTemperature, &
        V, &
        B, &
        volumeMatrix, &
        volumeMatrixOld, &
        matrixPrimaryDiagonal, &
        matrixSecondaryDiagonal, &
        heatConductivity, &
        heatConductivityMean, &
        heatCapacity)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        INTEGER, INTENT(IN) :: noOfSoilLayers
        INTEGER, INTENT(IN) :: noOfTempLayers
        INTEGER, INTENT(IN) :: noOfTempLayersPlus1
        REAL, INTENT(IN) :: soilSurfaceTemperature
        REAL, INTENT(IN) :: timeStep
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: soilMoistureConst
        REAL, INTENT(IN) :: baseTemp
        REAL, INTENT(IN) :: initialSurfaceTemp
        REAL, INTENT(IN) :: densityAir
        REAL, INTENT(IN) :: specificHeatCapacityAir
        REAL, INTENT(IN) :: densityHumus
        REAL, INTENT(IN) :: specificHeatCapacityHumus
        REAL, INTENT(IN) :: densityWater
        REAL, INTENT(IN) :: specificHeatCapacityWater
        REAL, INTENT(IN) :: quartzRawDensity
        REAL, INTENT(IN) :: specificHeatCapacityQuartz
        REAL, INTENT(IN) :: nTau
        REAL , DIMENSION(noOfTempLayers ), INTENT(IN) :: layerThickness
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: soilBulkDensity
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: saturation
        REAL , DIMENSION(noOfSoilLayers ), INTENT(IN) :: soilOrganicMatter
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: soilTemperature
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: V
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: B
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: volumeMatrix
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: volumeMatrixOld
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) ::  &
                matrixPrimaryDiagonal
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) ::  &
                matrixSecondaryDiagonal
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: heatConductivity
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) ::  &
                heatConductivityMean
        REAL , DIMENSION(: ), ALLOCATABLE , INTENT(INOUT) :: heatCapacity
        INTEGER:: groundLayer
        INTEGER:: bottomLayer
        INTEGER:: i
        INTEGER:: j
        INTEGER:: j_1
        REAL , DIMENSION(: ), ALLOCATABLE :: solution
        REAL , DIMENSION(: ), ALLOCATABLE :: matrixDiagonal
        REAL , DIMENSION(: ), ALLOCATABLE :: matrixLowerTriangle
        REAL , DIMENSION(: ), ALLOCATABLE :: heatFlow
        ALLOCATE(solution(noOfTempLayers))
        ALLOCATE(matrixDiagonal(noOfTempLayers))
        ALLOCATE(matrixLowerTriangle(noOfTempLayers))
        ALLOCATE(heatFlow(noOfTempLayers))
        !- Name: SoilLayerTemperature -Version: 1, -Time step: 1
        !- Description:
    !            * Title: Model of the soil layer temperatures
    !            * Authors: Michael Berg-Mohnicke
    !            * Reference: None
    !            * Institution: ZALF e.V.
    !            * ExtendedDescription: None
    !            * ShortDescription: Calculates the soil temperature at all soil layers
        !- inputs:
    !            * name: noOfSoilLayers
    !                          ** description : noOfSoilLayers
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : INT
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 20
    !                          ** unit : dimensionless
    !            * name: noOfTempLayers
    !                          ** description : noOfTempLayers=noOfSoilLayers+2
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : INT
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 22
    !                          ** unit : dimensionless
    !            * name: noOfTempLayersPlus1
    !                          ** description : for matrixSecondaryDiagonal
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : INT
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 23
    !                          ** unit : dimensionless
    !            * name: soilSurfaceTemperature
    !                          ** description : current soilSurfaceTemperature
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLE
    !                          ** max : 80.0
    !                          ** min : -50.0
    !                          ** default : 0.0
    !                          ** unit : °C
    !            * name: timeStep
    !                          ** description : timeStep
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 1.0
    !                          ** unit : dimensionless
    !            * name: soilMoistureConst
    !                          ** description : constant soilmoisture during the model run
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfSoilLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : m**3/m**3
    !            * name: baseTemp
    !                          ** description : baseTemperature
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 9.5
    !                          ** unit : °C
    !            * name: initialSurfaceTemp
    !                          ** description : initialSurfaceTemperature
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 10.0
    !                          ** unit : °C
    !            * name: densityAir
    !                          ** description : DensityAir
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 1.25
    !                          ** unit : kg/m**3
    !            * name: specificHeatCapacityAir
    !                          ** description : SpecificHeatCapacityAir
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 1005.0
    !                          ** unit : J/kg/K
    !            * name: densityHumus
    !                          ** description : DensityHumus
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 1300.0
    !                          ** unit : kg/m**3
    !            * name: specificHeatCapacityHumus
    !                          ** description : SpecificHeatCapacityHumus
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 1920.0
    !                          ** unit : J/kg/K
    !            * name: densityWater
    !                          ** description : DensityWater
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 1000.0
    !                          ** unit : kg/m**3
    !            * name: specificHeatCapacityWater
    !                          ** description : SpecificHeatCapacityWater
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 4192.0
    !                          ** unit : J/kg/K
    !            * name: quartzRawDensity
    !                          ** description : QuartzRawDensity
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 2650.0
    !                          ** unit : kg/m**3
    !            * name: specificHeatCapacityQuartz
    !                          ** description : SpecificHeatCapacityQuartz
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 750.0
    !                          ** unit : J/kg/K
    !            * name: nTau
    !                          ** description : NTau
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 0.65
    !                          ** unit : ?
    !            * name: layerThickness
    !                          ** description : layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : m
    !            * name: soilBulkDensity
    !                          ** description : bulkDensity
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfSoilLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : kg/m**3
    !            * name: saturation
    !                          ** description : saturation
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfSoilLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : m**3/m**3
    !            * name: soilOrganicMatter
    !                          ** description : soilOrganicMatter
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfSoilLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : m**3/m**3
    !            * name: soilTemperature
    !                          ** description : soilTemperature
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: V
    !                          ** description : V
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: B
    !                          ** description : B
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: volumeMatrix
    !                          ** description : volumeMatrix
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: volumeMatrixOld
    !                          ** description : volumeMatrixOld
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: matrixPrimaryDiagonal
    !                          ** description : matrixPrimaryDiagonal
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: matrixSecondaryDiagonal
    !                          ** description : matrixSecondaryDiagonal
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayersPlus1
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: heatConductivity
    !                          ** description : heatConductivity
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: heatConductivityMean
    !                          ** description : heatConductivityMean
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
    !            * name: heatCapacity
    !                          ** description : heatCapacity
    !                          ** inputtype : variable
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** default : 
    !                          ** unit : °C
        !- outputs:
    !            * name: soilTemperature
    !                          ** description : soilTemperature next day
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: V
    !                          ** description : V
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: B
    !                          ** description : B
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: volumeMatrix
    !                          ** description : volumeMatrix
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: volumeMatrixOld
    !                          ** description : volumeMatrixOld
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: matrixPrimaryDiagonal
    !                          ** description : matrixPrimaryDiagonal
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: matrixSecondaryDiagonal
    !                          ** description : matrixSecondaryDiagonal
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayersPlus1
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: heatConductivity
    !                          ** description : heatConductivity
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: heatConductivityMean
    !                          ** description : heatConductivityMean
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
    !            * name: heatCapacity
    !                          ** description : heatCapacity
    !                          ** variablecategory : state
    !                          ** datatype : DOUBLEARRAY
    !                          ** len : noOfTempLayers
    !                          ** max : 
    !                          ** min : 
    !                          ** unit : °C
        groundLayer = noOfTempLayers - 2
        bottomLayer = noOfTempLayers - 1
        DO i = 0 , noOfTempLayers-1, 1
            heatFlow(i+1) = 0.0
            matrixLowerTriangle(i+1) = 0.0
        END DO
        heatFlow(1) = soilSurfaceTemperature * B(1) * heatConductivityMean(1)
        DO i = 0 , noOfTempLayers-1, 1
            solution(i+1) = (volumeMatrixOld(i+1) + ((volumeMatrix(i+1) -  &
                    volumeMatrixOld(i+1)) / layerThickness(i+1))) * soilTemperature(i+1)  &
                    + heatFlow(i+1)
        END DO
        matrixDiagonal(1) = matrixPrimaryDiagonal(1)
        DO i = 1 , noOfTempLayers-1, 1
            matrixLowerTriangle(i+1) = matrixSecondaryDiagonal(i+1) /  &
                    matrixDiagonal((i - 1)+1)
            matrixDiagonal(i+1) = matrixPrimaryDiagonal(i+1) -  &
                    (matrixLowerTriangle(i+1) * matrixSecondaryDiagonal(i+1))
        END DO
        DO i = 1 , noOfTempLayers-1, 1
            solution(i+1) = solution(i+1) - (matrixLowerTriangle(i+1) *  &
                    solution((i - 1)+1))
        END DO
        solution(bottomLayer+1) = solution(bottomLayer+1) /  &
                matrixDiagonal(bottomLayer+1)
        DO i = 0 , bottomLayer-1, 1
            j = bottomLayer - 1 - i
            j_1 = j + 1
            solution(j+1) = solution(j+1) / matrixDiagonal(j+1) -  &
                    (matrixLowerTriangle(j_1+1) * solution(j_1+1))
        END DO
        DO i = 0 , noOfTempLayers-1, 1
            soilTemperature(i+1) = solution(i+1)
        END DO
        DO i = 0 , noOfSoilLayers-1, 1
            volumeMatrixOld(i+1) = volumeMatrix(i+1)
        END DO
        volumeMatrixOld(groundLayer+1) = volumeMatrix(groundLayer+1)
        volumeMatrixOld(bottomLayer+1) = volumeMatrix(bottomLayer+1)
    END SUBROUTINE model_soillayertemperature

END MODULE
