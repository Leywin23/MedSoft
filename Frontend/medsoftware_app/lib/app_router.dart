import 'package:flutter/material.dart';
import 'pages/patients_page.dart';
import 'pages/appointments_page.dart';
import 'pages/payments_page.dart';

class AppRouter {
  static const String initialRoute = PatientsPage.routeName;

  static Map<String, WidgetBuilder> get routes => {
        PatientsPage.routeName: (_) => const PatientsPage(),
        AppointmentsPage.routeName: (_) => const AppointmentsPage(),
        PaymentsPage.routeName: (_) => const PaymentsPage(),
      };
}