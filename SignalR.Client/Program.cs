
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5010/hubs/user")
    .Build();

/*
 * Naimplementujte odesílání zpráv z klienta:
 *
 * # Metoda Ping
 * - metoda se příjme na serveru a zpět stejnému klientovi odešle metodu Pong
 * - klient na metodu Pong musí poté poslouchat
 *
 * # Metoda Register
 * - metoda posílá v sobě nového uživatele new User("pepa");
 * - metoda se příjme na server a zpět pošle všem zaregistrovaným uživatelům metodu ReceiveRegister
 * - metoda ReceiveRegister obsahuje v sobě List<User>
 * - klient na metodu ReceiveRegister poslochá, poté vyprintuje všechny zaregistrované uživatele
 *
 * Každou metodu je potřeba zalogovat na serveru i na klintovi, takže například:
 * 1. klient odešle Ping
 * 2. Server příjme Ping -> vyprintuje "Metoda Ping"
 * 3. Server odešle Pong
 * 4. Klient příjme Pong -> vyprintuje "Metoda Pong"
 */

