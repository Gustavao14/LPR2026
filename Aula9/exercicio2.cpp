#include <iostream>
#include <vector>
#include <string>
#include <algorithm>

using namespace std;

// Função auxiliar para ordenar as strings pelo tamanho
bool compararPorTamanho(const string a, const string b) {
    return a.length() < b.length();
}

int main() {
    vector<string> nomes = { 
        "Ana", "Carlos", "Rui", "Mariana", "Leo", "Beatriz", "Eva", "Fernando" 
    };

    cout << "Nomes recebidos:\n";
    for (size_t i = 0; i < nomes.size(); ++i) {
        cout << nomes[i] << (i == nomes.size() - 1 ? "" : ", ");
    }
}