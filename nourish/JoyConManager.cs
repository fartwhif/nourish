using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using SDL2;

// ReSharper disable MemberCanBeMadeStatic.Local
// ReSharper disable CA1822

namespace nourish
{
    [SuppressMessage("ReSharper", "SwitchStatementMissingSomeEnumCasesNoDefault")]
    public sealed class JoyConManager : IDisposable
    {
        public delegate void JoyConEventDelegate(JoyConEvent evt);

        private readonly Dictionary<int, Controller> controllers = new();

        private bool running;

        public JoyConManager()
        {
            Start();
        }

        public void Dispose()
        {
            Stop();
            ReleaseUnmanagedResources();
            GC.SuppressFinalize(this);
        }

        public event JoyConEventDelegate OnJoyConEvent;

        private void ReleaseUnmanagedResources()
        {
            SDL.SDL_Quit();
        }

        ~JoyConManager()
        {
            ReleaseUnmanagedResources();
        }

        private void OnOnJoyConEvent(JoyConEvent evt)
        {
            OnJoyConEvent?.Invoke(evt);
        }

        private void Start()
        {
            new Thread(Start2).Start();
        }

        private void Start2()
        {
            running = true;
            if (Debugger.IsAttached) SDL.SDL_SetHint(SDL.SDL_HINT_WINDOWS_DISABLE_THREAD_NAMING, "1");
            if (SDL.SDL_Init(SDL.SDL_INIT_GAMECONTROLLER) != 0) throw new Exception("can't init SDL");
            while (running)
            while (running && SDL.SDL_WaitEvent(out var e) > 0)
                FromSdl(e);
        }

        private void Stop()
        {
            running = false;
        }

        private void FromSdl(SDL.SDL_Event e)
        {
            switch (e.type)
            {
                case SDL.SDL_EventType.SDL_JOYAXISMOTION:
                    JoyAxis(e.jaxis);
                    break;

                case SDL.SDL_EventType.SDL_JOYBUTTONDOWN:
                case SDL.SDL_EventType.SDL_JOYBUTTONUP:
                    JoyButton(e.jbutton);
                    break;

                case SDL.SDL_EventType.SDL_JOYDEVICEADDED:
                case SDL.SDL_EventType.SDL_JOYDEVICEREMOVED:
                    JoyDevice(e.jdevice);
                    break;

                case SDL.SDL_EventType.SDL_CONTROLLERAXISMOTION:
                    ConAxis(e.caxis);
                    break;

                case SDL.SDL_EventType.SDL_CONTROLLERBUTTONDOWN:
                case SDL.SDL_EventType.SDL_CONTROLLERBUTTONUP:
                    ConButton(e.cbutton);
                    break;

                case SDL.SDL_EventType.SDL_CONTROLLERDEVICEADDED:
                case SDL.SDL_EventType.SDL_CONTROLLERDEVICEREMOVED:
                    ConDevice(e.cdevice);
                    break;
            }
        }

        private void JoyAxis(SDL.SDL_JoyAxisEvent joyAxis)
        {
            if (!controllers.TryGetValue(joyAxis.which, out var controller)) return;
            OnOnJoyConEvent(new JoyConEvent
            {
                Controller = controller,
                JoyAxis = new AxisEvent
                {
                    AxisSource = (SDL.SDL_GameControllerAxis) joyAxis.axis,
                    Value = joyAxis.axisValue
                }
            });
        }

        private void JoyButton(SDL.SDL_JoyButtonEvent joyButton)
        {
            if (!controllers.TryGetValue(joyButton.which, out var controller)) return;
            OnOnJoyConEvent(new JoyConEvent
            {
                Controller = controller,
                JoyButton = new ButtonEvent
                {
                    Type = joyButton.type,
                    Button = (SDL.SDL_GameControllerButton) joyButton.button
                }
            });
        }

        private void JoyDevice(SDL.SDL_JoyDeviceEvent joyDevice)
        {
            switch (joyDevice.type)
            {
                case SDL.SDL_EventType.SDL_JOYDEVICEADDED:
                    var instanceId = SDL.SDL_JoystickGetDeviceInstanceID(joyDevice.which);
                    if (controllers.ContainsKey(instanceId)) break;
                    var joy = SDL.SDL_JoystickOpen(joyDevice.which);
                    controllers[instanceId] = new Controller
                    {
                        hJoystick = joy,
                        hController = IntPtr.Zero
                    };
                    break;
                case SDL.SDL_EventType.SDL_JOYDEVICEREMOVED:
                    if (!controllers.ContainsKey(joyDevice.which)) break;
                    SDL.SDL_JoystickClose(controllers[joyDevice.which].hJoystick);
                    controllers.Remove(joyDevice.which);
                    break;
            }
        }

        private void ConAxis(SDL.SDL_ControllerAxisEvent conAxis)
        {
            if (!controllers.TryGetValue(conAxis.which, out var controller)) return;
            OnOnJoyConEvent(new JoyConEvent
            {
                Controller = controller,
                ConAxis = new AxisEvent
                {
                    AxisSource = (SDL.SDL_GameControllerAxis) conAxis.axis,
                    Value = conAxis.axisValue
                }
            });
        }

        private void ConButton(SDL.SDL_ControllerButtonEvent conButton)
        {
            if (!controllers.TryGetValue(conButton.which, out var controller)) return;
            OnOnJoyConEvent(new JoyConEvent
            {
                Controller = controller,
                ConButton = new ButtonEvent
                {
                    Type = conButton.type,
                    Button = (SDL.SDL_GameControllerButton) conButton.button
                }
            });
        }

        private void ConDevice(SDL.SDL_ControllerDeviceEvent conDevice)
        {
            switch (conDevice.type)
            {
                case SDL.SDL_EventType.SDL_CONTROLLERDEVICEADDED:
                    var controller = SDL.SDL_GameControllerOpen(conDevice.which);
                    var hJoystick = SDL.SDL_GameControllerGetJoystick(controller);
                    var instanceId = SDL.SDL_JoystickGetDeviceInstanceID(conDevice.which);
                    controllers[instanceId] = new Controller
                    {
                        hJoystick = hJoystick,
                        hController = controller
                    };
                    break;
                case SDL.SDL_EventType.SDL_CONTROLLERDEVICEREMOVED:
                    SDL.SDL_GameControllerClose(controllers[conDevice.which].hController);
                    controllers.Remove(conDevice.which);
                    break;
            }
        }

        public class Controller
        {
            // ReSharper disable once InconsistentNaming
            public IntPtr hController { get; init; }

            // ReSharper disable once InconsistentNaming
            public IntPtr hJoystick { get; init; }
        }

        public class AxisEvent
        {
            public SDL.SDL_GameControllerAxis AxisSource { get; init; }
            public short Value { get; init; }

            public override string ToString()
            {
                return $"{AxisSource} {Value}";
            }
        }

        public class ButtonEvent
        {
            public SDL.SDL_EventType Type { get; init; }
            public SDL.SDL_GameControllerButton Button { get; init; }

            public override string ToString()
            {
                return $"{Type} {Button}";
            }
        }

        [SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
        public class JoyConEvent
        {
            public Controller Controller { get; init; }
            public AxisEvent JoyAxis { get; init; }
            public ButtonEvent JoyButton { get; init; }
            public AxisEvent ConAxis { get; init; }
            public ButtonEvent ConButton { get; init; }
        }
    }
}