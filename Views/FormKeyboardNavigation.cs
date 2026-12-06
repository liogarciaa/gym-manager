using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace GymManager.Views;

internal static class FormKeyboardNavigation
{
    public static bool MoveToNextInput(DependencyObject scope)
    {
        if (Keyboard.FocusedElement is not UIElement initial || !IsInput(initial))
        {
            return false;
        }

        if (initial is ComboBox { IsDropDownOpen: true })
        {
            return false;
        }

        UIElement current = initial;
        HashSet<DependencyObject> visited = [initial];
        for (int attempt = 0; attempt < 128; attempt++)
        {
            if (!current.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next)) ||
                Keyboard.FocusedElement is not DependencyObject next)
            {
                break;
            }

            if (!IsWithinScope(next, scope))
            {
                break;
            }

            if (!visited.Add(next))
            {
                Keyboard.Focus(initial);
                return false;
            }

            if (next is Button { IsDefault: true })
            {
                Keyboard.Focus(initial);
                return false;
            }

            if (IsInput(next) && next is UIElement nextInput)
            {
                Keyboard.Focus(nextInput);
                return true;
            }

            if (next is not UIElement nextElement)
            {
                break;
            }

            current = nextElement;
        }

        Keyboard.Focus(initial);
        return false;
    }

    private static bool IsInput(DependencyObject element)
    {
        return element switch
        {
            TextBox { IsEnabled: true, IsReadOnly: false, AcceptsReturn: false } => true,
            PasswordBox { IsEnabled: true } => true,
            ComboBox { IsEnabled: true, IsDropDownOpen: false } => true,
            DatePicker { IsEnabled: true } => true,
            _ => false
        };
    }

    private static bool IsWithinScope(DependencyObject element, DependencyObject scope)
    {
        DependencyObject? current = element;
        while (current is not null)
        {
            if (ReferenceEquals(current, scope))
            {
                return true;
            }

            current = GetParent(current);
        }

        return false;
    }

    private static DependencyObject? GetParent(DependencyObject element)
    {
        if (element is Visual || element is Visual3D)
        {
            return VisualTreeHelper.GetParent(element);
        }

        if (element is ContentElement contentElement)
        {
            return ContentOperations.GetParent(contentElement) ??
                   (contentElement as FrameworkContentElement)?.Parent;
        }

        return LogicalTreeHelper.GetParent(element);
    }
}
