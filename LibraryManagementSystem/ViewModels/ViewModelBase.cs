using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        // =========================
        // INotifyPropertyChanged
        // =========================

        // a feature that help for subscribe with WPF binding instead manual subscribe
        public event PropertyChangedEventHandler PropertyChanged;

        // propertyChanged is like a speaker to spread the message to customer (UI)
        protected void OnPropertyChanged(string propertyName)
        {
            //check have any UI are listening if yes then return the msg 
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // =========================
        // INotifyDataErrorInfo
        // =========================
        protected readonly Dictionary<string, List<string>> _errors
          = new Dictionary<string, List<string>>();

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public bool HasErrors => _errors.Any();

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return null;

            return _errors.ContainsKey(propertyName)
                ? _errors[propertyName]
                : null;
        }

        protected void AddError(string propertyName, string error)
        {
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();

            if (!_errors[propertyName].Contains(error))
            {
                _errors[propertyName].Add(error);
                ErrorsChanged?.Invoke(
                    this,
                    new DataErrorsChangedEventArgs(propertyName)
                );
            }
        }

        protected void ClearErrors(string propertyName)
        {
            if (_errors.ContainsKey(propertyName))
            {
                _errors.Remove(propertyName);
                ErrorsChanged?.Invoke(
                    this,
                    new DataErrorsChangedEventArgs(propertyName)
                );
            }
        }
    }
}
