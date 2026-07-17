// 1- Classe abstrata x Classe Concreta
Uma classe abstrata pode ser definida como um modelo genérico que serve apenas de base para outras classes seguirem, não podendo ser instanciada. A classe concreta é uma classe 100% finalizada, que possui todo o seu código implementado e pode ser instanciada livremente, gerando objetos na memória. 

// 2- Classe Concreta x Classe Estática
A classe concreta permite a criação de vários objetos independentes com o comando new e suporta herança. Já a classe estática é única no sistema, nunca pode ser instanciada (não usa new) nem participar de heranças, e seus membros são acessados chamando diretamente o nome da classe.  

// 3- Método abstrato de uma classe abstrata
É um método declarado sem corpo (sem código) que serve como uma regra. Ele obriga todas as classes filhas concretas a implementarem a lógica desse método utilizando o comando override.

// 4- Método de instância x Método de classe (estático)
O método de instância pertence ao objeto gerado, exigindo que a classe seja instanciada primeiro para que o método possa ser usado. O método de classe (estático) pertence à própria classe e pode ser invocado diretamente pelo nome da classe, sem precisar criar um objeto.

// 5- Classe abstrata x Interface
A classe abstrata estabelece herança (relação "é um"), pode ter métodos com código pronto e variáveis, e uma classe só pode herdar de apenas uma classe mãe abstrata. A interface é um contrato puro (relação "sabe fazer"), que não guarda variáveis, sendo que uma única classe pode implementar várias interfaces ao mesmo tempo. 