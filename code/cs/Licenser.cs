// DOC
Sinumerik.Advanced.Licenser.LicenseKey = "<insert your license code here>";

// DOC
var license = Licenser.LicenseInfo;
Console.WriteLine("Evaluation: {0}, expired: {1}", license.IsEvaluation, license.IsExpired);
Console.WriteLine("Expires: {0}", license.ExpiryDate);
Console.WriteLine("{0}: {1}", license.Type.Name, license.Type.Description);

// DOC
Licenser.ThrowIfUnlicensed();
Licenser.FailIfEvaluation();
