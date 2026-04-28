using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        BankTransferConfig config = new BankTransferConfig();
        string configPath = "bank_transfer_config.json";

        if (File.Exists(configPath))
        {
            string jsonString = File.ReadAllText(configPath);
            config = JsonSerializer.Deserialize<BankTransferConfig>(jsonString);
        }

        Console.WriteLine(config.lang == "en" ?
            "Please insert the amount of money to transfer:" :
            "Masukkan jumlah uang yang akan di-transfer:");

        if (!int.TryParse(Console.ReadLine(), out int inputNominal)) return;

        int fee = (inputNominal <= config.transfer.threshold) ?
            config.transfer.low_fee : config.transfer.high_fee;
        int total = inputNominal + fee;

        if (config.lang == "en")
        {
            Console.WriteLine($"Transfer fee = {fee}");
            Console.WriteLine($"Total amount = {total}");
        }
        else
        {
            Console.WriteLine($"Biaya transfer = {fee}");
            Console.WriteLine($"Total biaya = {total}");
        }

        Console.WriteLine(config.lang == "en" ? "Select transfer method:" : "Pilih metode transfer:");
        for (int i = 0; i < config.methods.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {config.methods[i]}");
        }
        string methodChoice = Console.ReadLine();

        string confirmToken = (config.lang == "en") ? config.confirmation.en : config.confirmation.id;

        Console.WriteLine(config.lang == "en" ?
            $"Please type \"{confirmToken}\" to confirm the transaction:" :
            $"Ketik \"{confirmToken}\" untuk mengkonfirmasi transaksi:");

        string inputConfirm = Console.ReadLine();

        if (inputConfirm == confirmToken)
        {
            Console.WriteLine(config.lang == "en" ? "The transfer is completed" : "Proses transfer berhasil");
        }
        else
        {
            Console.WriteLine(config.lang == "en" ? "Transfer is cancelled" : "Transfer dibatalkan");
        }
    }
}