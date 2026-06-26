using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using AutoKeyboardMacro.Services;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AutoKeyboardMacro.Host
{
    public class AppRuntimeHost
    {
        private readonly RawInputKeyboardRouter _router;
        

        public AppRuntimeHost(
            RawInputKeyboardRouter router
           )
        {
            _router = router;

        }

        public void Start(Window window)
        {
            _router.Attach(window);

        }
    }
}
