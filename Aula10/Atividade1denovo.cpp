#include <iostream>
#include <iomanip>

using namespace std;

class Retangulo {
public:
    double Altura;
    double Largura;

    double calcArea() {
        return Largura * Altura;
    }

    double calcPerimetro() {
        return 2.0 * (Largura + Altura);
    }
};

int main() {
    Retangulo ret;

    cout << "Digite a largura do retangulo: ";
    cin >> ret.Largura;

    cout << "Digite a altura do retangulo: ";
    cin >> ret.Altura;

    cout << fixed << setprecision(2);
    cout << "AREA = " << ret.calcArea() << endl;
    cout << "PERIMETRO = " << ret.calcPerimetro() << endl;

    return 0;
}