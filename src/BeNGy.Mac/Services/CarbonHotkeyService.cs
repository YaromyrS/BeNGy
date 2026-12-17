using System.Runtime.InteropServices;
using BeNGy.Resources;
using BeNGy.Services.Interfaces;

namespace BeNGy.Mac.Services;

/// <summary>
/// The global hotkey through Carbon's RegisterEventHotKey: it works in every
/// app and, unlike an event tap, needs no Accessibility permission. Carbon
/// delivers the key on the main thread.
/// </summary>
internal sealed class CarbonHotkeyService : IHotkeyService
{
    private const string Carbon = "/System/Library/Frameworks/Carbon.framework/Carbon";
    private const uint Signature = 0x424E4759;          // 'BNGY'
    private const uint EventClassKeyboard = 0x6B657962; // 'keyb'
    private const uint EventHotKeyPressed = 5;
    private const int HotKeyExists = -9878;             // eventHotKeyExistsErr

    [StructLayout(LayoutKind.Sequential)]
    private struct EventTypeSpec
    {
        public uint EventClass;
        public uint EventKind;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct EventHotKeyId
    {
        public uint Signature;
        public uint Id;
    }

    private delegate int EventHandlerProc(IntPtr callRef, IntPtr eventRef, IntPtr userData);

    [DllImport(Carbon)]
    private static extern IntPtr GetApplicationEventTarget();

    [DllImport(Carbon)]
    private static extern int InstallEventHandler(IntPtr target, EventHandlerProc handler, nuint typeCount,
        EventTypeSpec[] types, IntPtr userData, out IntPtr handlerRef);

    [DllImport(Carbon)]
    private static extern int RemoveEventHandler(IntPtr handlerRef);

    [DllImport(Carbon)]
    private static extern int RegisterEventHotKey(uint keyCode, uint modifiers, EventHotKeyId id,
        IntPtr target, uint options, out IntPtr hotKeyRef);

    [DllImport(Carbon)]
    private static extern int UnregisterEventHotKey(IntPtr hotKeyRef);

    // Carbon keeps a pointer to it: the delegate must outlive the handler.
    private readonly EventHandlerProc _handler;
    private IntPtr _handlerRef;
    private IntPtr _hotKeyRef;

    public CarbonHotkeyService() => _handler = OnHotKey;

    public event EventHandler? HotkeyPressed;

    public bool IsRegistered => _hotKeyRef != IntPtr.Zero;

    public HotkeyRegistrationResult RegisterHotkey(HotkeyModifiers modifiers, HotkeyKey key)
    {
        UnregisterHotkey();

        if (modifiers == HotkeyModifiers.None)
            return HotkeyRegistrationResult.Failed(Strings.Hotkey_NeedsModifier);
        if (MacKeyCodes.ToKeyCode(key) is not { } keyCode)
            return HotkeyRegistrationResult.Failed(Strings.Hotkey_RegisterFailed);

        if (_handlerRef == IntPtr.Zero)
        {
            var types = new[] { new EventTypeSpec { EventClass = EventClassKeyboard, EventKind = EventHotKeyPressed } };
            var installed = InstallEventHandler(GetApplicationEventTarget(), _handler, (nuint)types.Length, types, IntPtr.Zero, out _handlerRef);
            if (installed != 0)
                return HotkeyRegistrationResult.Failed(string.Format(Strings.Hotkey_RegisterFailedCode, installed));
        }

        var id = new EventHotKeyId { Signature = Signature, Id = 1 };
        var status = RegisterEventHotKey(keyCode, MacKeyCodes.ToCarbonModifiers(modifiers), id, GetApplicationEventTarget(), 0, out _hotKeyRef);
        return status switch
        {
            0 => HotkeyRegistrationResult.Success(),
            HotKeyExists => HotkeyRegistrationResult.Failed(Strings.Hotkey_InUse),
            _ => HotkeyRegistrationResult.Failed(string.Format(Strings.Hotkey_RegisterFailedCode, status)),
        };
    }

    public void UnregisterHotkey()
    {
        if (_hotKeyRef == IntPtr.Zero) return;
        UnregisterEventHotKey(_hotKeyRef);
        _hotKeyRef = IntPtr.Zero;
    }

    public void Dispose()
    {
        UnregisterHotkey();
        if (_handlerRef != IntPtr.Zero)
        {
            RemoveEventHandler(_handlerRef);
            _handlerRef = IntPtr.Zero;
        }
    }

    private int OnHotKey(IntPtr callRef, IntPtr eventRef, IntPtr userData)
    {
        HotkeyPressed?.Invoke(this, EventArgs.Empty);
        return 0; // noErr: handled
    }
}
