#include <iostream>
#include <iomanip>
#include <string>

using namespace std;

class Aluno {
public:
    string matricula;
    string nome;
    double prova1;
    double prova2;
    double trabalho;

    double media() {
        double somaPesos = 2.5 + 2.5 + 2.0; // 7.0
        return ((prova1 * 2.5) + (prova2 * 2.5) + (trabalho * 2.0)) / somaPesos;
    }

    double final() {
        double m = media();
        if (m < 60.0) {
              return 60.0 - m;
        }
        return 0.0;
    }
};

int main() {
    Aluno aluno;

    cout << "Digite a matricula: ";
    getline(cin >> ws, aluno.matricula);

    cout << "Digite o nome do aluno: ";
    getline(cin, aluno.nome);

    cout << "Digite a nota da prova 1: ";
    cin >> aluno.prova1;

    cout << "Digite a nota da prova 2: ";
    cin >> aluno.prova2;

    cout << "Digite a nota do trabalho: ";
    cin >> aluno.trabalho;

    double m = aluno.media();
    double precisaFinal = aluno.final();

    cout << fixed << setprecision(2);
    cout << "\n--- Resultado ---" << endl;
    cout << "Matricula: " << aluno.matricula << endl;
    cout << "Nome: " << aluno.nome << endl;
    cout << "Media: " << m << endl;

    if (precisaFinal > 0.0) {
        cout << "Situacao: Prova final (precisa de " << precisaFinal << ")" << endl;
    } else {
        cout << "Situacao: Aprovado direto (nao precisa de final: 0.00)" << endl;
    }

    return 0;
}