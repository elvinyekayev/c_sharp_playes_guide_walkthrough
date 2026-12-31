namespace The_Locked_Door
{
    internal class Door
    {
        public DoorState State { get; private set; }

        private int _passcode;

        public Door(int initialPassCode)
        {
            _passcode = initialPassCode;
            State = DoorState.Closed;
        }

        public void Open()
        {
            if (State == DoorState.Closed)
                State = DoorState.Open;

        }
        public void Close()
        {
            if (State == DoorState.Open)
                State = DoorState.Closed;
        }

        public bool Lock()
        {
            if (State == DoorState.Closed)
            {
                State = DoorState.Locked;
            return true;
            }
            return false;
        }
        public void Unlock(int passcode)
        {
            if (State == DoorState.Locked && passcode == _passcode)
                State = DoorState.Closed;
        }

        public PasscodeChangeResult ChangePassCode(int currentPassCode, int newPassCode)
        {
            if (currentPassCode != _passcode)
            {
                return PasscodeChangeResult.IncorrectCurrentPasscode;
            }
            else if (newPassCode == _passcode)
            {
                return PasscodeChangeResult.SameAsPasscode;
            }
            else
            {
                _passcode = newPassCode;
                return PasscodeChangeResult.Success;
            }
        }
    }
}
