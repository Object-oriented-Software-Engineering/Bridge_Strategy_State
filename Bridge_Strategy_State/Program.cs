using Bridge_Bridge;

namespace Demo {
    internal class Program {
        static void Main(string[] args) {
            Bridge_Bridge.Client c1 = new Bridge_Bridge.Client();
            //c1.Process1();

            Bridge_Strategy.Client c2 = new Bridge_Strategy.Client();
            //c2.Process1();

            Bridge_State.Client c3 = new Bridge_State.Client();
            c3.Process1();
        }
    }
}
