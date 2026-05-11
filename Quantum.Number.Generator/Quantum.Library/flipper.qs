namespace QuantumQsharp {
    open Microsoft.Quantum.Intrinsic;
    open Microsoft.Quantum.Measurement;
    open Microsoft.Quantum.Canon;

    operation CoinFlip() : Result {
        use q = Qubit();
        H(q);                  // superpozycja – 50/50
        let r = M(q);          // pomiar: Zero lub One
        Reset(q);
        return r;
    }
}