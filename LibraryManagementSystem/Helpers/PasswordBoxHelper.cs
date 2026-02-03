using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManagementSystem.Helpers
{
    public static class PasswordBoxHelper
    {
        public static readonly DependencyProperty BoundPasswordProperty =
      DependencyProperty.RegisterAttached(
          "BoundPassword",
          typeof(SecureString),
          typeof(PasswordBoxHelper),
          new PropertyMetadata(null, OnBoundPasswordChanged));

        public static SecureString GetBoundPassword(DependencyObject dp)
            => (SecureString)dp.GetValue(BoundPasswordProperty);

        public static void SetBoundPassword(DependencyObject dp, SecureString value)
            => dp.SetValue(BoundPasswordProperty, value);

        public static readonly DependencyProperty BindPasswordProperty =
            DependencyProperty.RegisterAttached(
                "BindPassword",
                typeof(bool),
                typeof(PasswordBoxHelper),
                new PropertyMetadata(false, OnBindPasswordChanged));

        public static bool GetBindPassword(DependencyObject dp)
            => (bool)dp.GetValue(BindPasswordProperty);

        public static void SetBindPassword(DependencyObject dp, bool value)
            => dp.SetValue(BindPasswordProperty, value);

        private static void OnBindPasswordChanged(
            DependencyObject dp,
            DependencyPropertyChangedEventArgs e)
        {
            if (dp is PasswordBox pb)
            {
                if ((bool)e.NewValue)
                    pb.PasswordChanged += PasswordChanged;
                else
                    pb.PasswordChanged -= PasswordChanged;
            }
        }

        private static void OnBoundPasswordChanged(
            DependencyObject dp,
            DependencyPropertyChangedEventArgs e)
        {
            // 不反向写回，避免明文
        }

        private static void PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox pb)
            {
                SetBoundPassword(pb, pb.SecurePassword.Copy());
            }
        }
    }
}
