#include <iostream>
#include <iomanip>
#include <string>

using namespace std;

class Funcionario {
public:
    string nome;
    double salarioBruto;

    double calcularImposto() {
        if (salarioBruto <= 2000.0) {
            return salarioBruto * 0.10;
        } else if (salarioBruto <= 3000.0) {
            return salarioBruto * 0.15;
        } else {
            return salarioBruto * 0.20;
        }
    }

    double salarioLiquido() {
        return salarioBruto - calcularImposto();
    }

    void aumentarSalario(double porcentagem) {
        salarioBruto += salarioBruto * (porcentagem / 100.0);
    }

    void mostrarDados() {
        cout << fixed << setprecision(2);
        cout << "Nome: " << nome << endl;
        cout << "Salario Liquido: R$ " << salarioLiquido() << endl;
    }
};

int main() {
    Funcionario func;
    double porcentagem;

    cout << "Digite o nome do funcionario: ";
    getline(cin >> ws, func.nome);

    cout << "Digite o salario bruto: ";
    cin >> func.salarioBruto;

    cout << " Dados iniciais " << endl;
    func.mostrarDados();

    cout << "Digite a porcentagem para aumentar o salario: ";
    cin >> porcentagem;

    func.aumentarSalario(porcentagem);

    cout << " Dados atualizados " << endl;
    func.mostrarDados();

    return 0;
}