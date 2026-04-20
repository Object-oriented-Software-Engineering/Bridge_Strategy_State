using System;
using System.Collections.Generic;
using System.Text;

namespace Bridge_State {
    public class Client {
        public Client() { }
        public void Process1() {
            State_Shape shape = new Cube(10);
            shape.Volume();
            shape.Volume();
        }
    }

    public abstract class State_Shape {

        public enum ConverterState{
            SI, Imperial
        }

        protected Dictionary<ConverterState,IShapeMetricUnit> m_metricUnitConverter;
        protected IShapeMetricUnit m_currentState;
        protected ConverterState m_converterState;

        public State_Shape() {
            m_metricUnitConverter = new Dictionary<ConverterState, IShapeMetricUnit>() {
                { ConverterState.SI, new SIMetricUnits() },
                { ConverterState.Imperial, new ImperialMetricUnits() }
            };
            m_currentState = m_metricUnitConverter[ConverterState.SI];
        }

        public void ChangeState(ConverterState newstate) {
            m_currentState = m_metricUnitConverter[newstate];
            m_converterState = newstate;
        }

        public abstract double Volume();
        public abstract double CoverArea();
    }

    public class Cube : State_Shape {
        double m_SIside;

        public Cube(double SISide) :
            base() { m_SIside = SISide; }
        public override double Volume() {
            double volume = Math.Pow(m_currentState.GetMagnitude(m_SIside), 3);
            Console.WriteLine($"Volume:{volume} {m_currentState.UnitString()}^3");
            ChangeState(m_converterState==ConverterState.SI? ConverterState.Imperial:ConverterState.SI);
            return volume;
        }

        public override double CoverArea() {
            double coverArea = 6 * Math.Pow(m_currentState.GetMagnitude(m_SIside), 2);
            Console.WriteLine($"Cover Area:{coverArea} {m_currentState.UnitString()}^2");
            ChangeState(m_converterState == ConverterState.SI ? ConverterState.Imperial : ConverterState.SI);
            return coverArea;
        }
    }

    public class Sphere : State_Shape {
        double m_SIradius;
        public Sphere(double SIRadius) :
            base() { m_SIradius = SIRadius; }
        public override double Volume() {
            double volume = (4 / 3) * Math.PI * Math.Pow(m_currentState.GetMagnitude(m_SIradius), 3);
            Console.WriteLine($"Volume:{volume} {m_currentState.UnitString()}^3");
            ChangeState(m_converterState == ConverterState.SI ? ConverterState.Imperial : ConverterState.SI);
            return volume;
        }

        public override double CoverArea() {
            double coverArea = 4 * Math.PI * Math.Pow(m_currentState.GetMagnitude(m_SIradius), 2);
            Console.WriteLine($"Cover Area:{coverArea} {m_currentState.UnitString()}^2");
            ChangeState(m_converterState == ConverterState.SI ? ConverterState.Imperial : ConverterState.SI);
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
