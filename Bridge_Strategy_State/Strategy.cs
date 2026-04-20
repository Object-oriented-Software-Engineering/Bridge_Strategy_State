using Bridge_Bridge;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bridge_Strategy {

    public class Client {
        public Client() { }
        public void Process1() {
            Bridge_Shape shape = new Cube(10);
            shape.SetMetricUnitConverter(new SIMetricUnits());
            shape.Volume();
            shape.SetMetricUnitConverter(new ImperialMetricUnits());
            shape.Volume();
        }
    }

    public abstract class Bridge_Shape {

        protected IShapeMetricUnit m_metricUnitConverter;

        public Bridge_Shape() {
            m_metricUnitConverter = new SIMetricUnits();
        }

        public Bridge_Shape(IShapeMetricUnit metricUnitConverter) {
            m_metricUnitConverter = metricUnitConverter;
        }

        public void SetMetricUnitConverter( IShapeMetricUnit metricUnit) {
            m_metricUnitConverter = metricUnit;
        }

        public abstract double Volume();
        public abstract double CoverArea();
    }

    public class Cube : Bridge_Shape {
        double m_SIside;




        public Cube(double SISide) :
            base() { m_SIside = SISide; }
        public override double Volume() {
            double volume = Math.Pow(m_metricUnitConverter.GetMagnitude(m_SIside), 3);
            Console.WriteLine($"Volume:{volume} {m_metricUnitConverter.UnitString()}^3");
            return volume;
        }

        public override double CoverArea() {
            double coverArea = 6 * Math.Pow(m_metricUnitConverter.GetMagnitude(m_SIside), 2);
            Console.WriteLine($"Cover Area:{coverArea} {m_metricUnitConverter.UnitString()}^2");
            return coverArea;
        }
    }

    public class Sphere : Bridge_Shape {
        double m_SIradius;
        public Sphere(double SIRadius) :
            base() { m_SIradius = SIRadius; }
        public override double Volume() {
            double volume = (4 / 3) * Math.PI * Math.Pow(m_metricUnitConverter.GetMagnitude(m_SIradius), 3);
            Console.WriteLine($"Volume:{volume} {m_metricUnitConverter.UnitString()}^3");
            return volume;
        }

        public override double CoverArea() {
            double coverArea = 4 * Math.PI * Math.Pow(m_metricUnitConverter.GetMagnitude(m_SIradius), 2);
            Console.WriteLine($"Cover Area:{coverArea} {m_metricUnitConverter.UnitString()}^2");
            return coverArea;
        }
    }

    public interface IShapeMetricUnit {
        double GetMagnitude(double SImagnitutude);
        string UnitString();
    }

    public class SIMetricUnits : IShapeMetricUnit {

        public SIMetricUnits() { }
        public double GetMagnitude(double SImagnitutude) {
            return SImagnitutude;
        }
        public string UnitString() {
            return "m";
        }
    }

    public class ImperialMetricUnits : IShapeMetricUnit {
        public ImperialMetricUnits() { }

        public double GetMagnitude(double SImagnitutude) {
            return SImagnitutude / 2.54;
        }

        public string UnitString() {
            return "inches";
        }
    }
}
