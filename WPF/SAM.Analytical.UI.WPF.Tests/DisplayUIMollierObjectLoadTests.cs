// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
using SAM.Core;
using SAM.Core.Mollier;
using SAM.Core.Mollier.UI;
using SAM.Geometry.Mollier;
using System;
using System.Drawing;
using Xunit;

namespace SAM.Analytical.UI.WPF.Tests
{
    public class DisplayUIMollierObjectLoadTests
    {
        [Fact]
        public void LatentLoad_IsKilowatts_AndSensiblePlusLatentIsCloseToTotal()
        {
            MollierPoint start = new MollierPoint(30.0, 0.014, Standard.Pressure);
            CoolingProcess coolingProcess = start.CoolingProcess(15.0);
            Assert.NotNull(coolingProcess);
            UIMollierProcess uiProcess = new UIMollierProcess(coolingProcess, Color.Blue);
            DisplayUIMollierObject display = new DisplayUIMollierObject(uiProcess, 1, 1.0, Units.UnitType.CubicMeterPerSecond);

            double humidityRatioDifference = coolingProcess.Start.HumidityRatio - coolingProcess.End.HumidityRatio;
            double massFlow = 1.0 * coolingProcess.End.Density();
            double expectedLatentLoad = SAM.Core.Query.Round(SAM.Core.Mollier.Query.LatentLoad_ByMassFlow(humidityRatioDifference, massFlow), 0.01);

            Assert.NotNull(display.LatentLoad);
            Assert.Equal(expectedLatentLoad, display.LatentLoad.Value, 6);
            Assert.True(display.LatentLoad.Value > 1.0);

            Assert.NotNull(display.TotalLoad);
            Assert.NotNull(display.SensibleLoad);
            double totalLoad = display.TotalLoad.Value;
            double combinedLoad = display.SensibleLoad.Value + display.LatentLoad.Value;
            Assert.InRange(Math.Abs(totalLoad - combinedLoad), 0.0, Math.Max(1.0, Math.Abs(totalLoad) * 0.05));
        }

        [Fact]
        public void DewPointTemperature_ForPoint_ShowsDewPointNotWetBulb()
        {
            MollierPoint point = new MollierPoint(30.0, 0.010, Standard.Pressure);
            UIMollierPoint uiPoint = new UIMollierPoint(point);
            DisplayUIMollierObject display = new DisplayUIMollierObject(uiPoint);

            double expectedDewPoint = SAM.Core.Query.Round(uiPoint.DewPointTemperature(), 0.01);

            Assert.NotNull(display.DewPointTemperature);
            Assert.Equal(expectedDewPoint, display.DewPointTemperature.Value, 6);
            Assert.NotNull(display.WetBulbTemperature);
            Assert.True(display.DewPointTemperature.Value < display.WetBulbTemperature.Value);
        }
    }
}
