using System;
using System.Collections.Generic;

public class BankTransferConfig
{
    public string lang { get; set; }
    public TransferConfig transfer { get; set; }
    public List<string> methods { get; set; }
    public ConfirmationConfig confirmation { get; set; }

    public BankTransferConfig()
    {
        lang = "en";
        transfer = new TransferConfig { threshold = 25000000, low_fee = 6500, high_fee = 15000 };
        methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
        confirmation = new ConfirmationConfig { en = "yes", id = "ya" };
    }
}

public class TransferConfig
{
    public int threshold { get; set; }
    public int low_fee { get; set; }
    public int high_fee { get; set; }
}

public class ConfirmationConfig
{
    public string en { get; set; }
    public string id { get; set; }
}