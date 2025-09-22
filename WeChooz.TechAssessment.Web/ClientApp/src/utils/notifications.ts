import React from 'react';
import { notifications } from '@mantine/notifications';
import { IconCheck, IconX, IconAlertTriangle, IconInfoCircle } from '@tabler/icons-react';
export type NotificationType = 'success' | 'error' | 'warning' | 'info';
interface NotificationConfig {
  title: string;
  message: string;
  type: NotificationType;
  autoClose?: number | boolean;
  withBorder?: boolean;
}
const getIcon = (type: NotificationType) => {
  switch (type) {
    case 'success':
      return IconCheck;
    case 'error':
      return IconX;
    case 'warning':
      return IconAlertTriangle;
    case 'info':
      return IconInfoCircle;
    default:
      return IconInfoCircle;
  }
};
const getColor = (type: NotificationType) => {
  switch (type) {
    case 'success':
      return 'green';
    case 'error':
      return 'red';
    case 'warning':
      return 'orange';
    case 'info':
      return 'blue';
    default:
      return 'blue';
  }
};
const show = ({ title, message, type, autoClose = 5000, withBorder = true }: NotificationConfig) => {
  const Icon = getIcon(type);
  notifications.show({
    title,
    message,
    color: getColor(type),
    icon: React.createElement(Icon, { size: 18 }),
    autoClose,
    withBorder,
    radius: 'md',
    withCloseButton: true,
  });
};

export const notify = {

  auth: {
    loginSuccess: (userName: string) => show({
      title: 'Connexion réussie',
      message: `Bienvenue, ${userName}!`,
      type: 'success',
    }),
    loginError: (error?: string) => show({
      title: 'Erreur de connexion',
      message: error || 'Identifiants incorrects. Veuillez réessayer.',
      type: 'error',
    }),
    logoutSuccess: () => show({
      title: 'Déconnexion',
      message: 'Vous avez été déconnecté avec succès.',
      type: 'info',
      autoClose: 3000,
    }),
  },

  participants: {
    enrolled: (count: number, sessionName?: string) => show({
      title: 'Inscription réussie',
      message: `${count} participant${count > 1 ? 's' : ''} inscrit${count > 1 ? 's' : ''} ${sessionName ? `à "${sessionName}"` : 'à la session'}.`,
      type: 'success',
    }),
    removed: (participantName?: string, sessionName?: string) => show({
      title: 'Participant retiré',
      message: `${participantName || 'Le participant'} a été retiré ${sessionName ? `de "${sessionName}"` : 'de la session'}.`,
      type: 'info',
    }),
    enrollError: (error?: string) => show({
      title: 'Erreur d\'inscription',
      message: error || 'Impossible d\'inscrire le(s) participant(s). Veuillez réessayer.',
      type: 'error',
    }),
    removeError: (error?: string) => show({
      title: 'Erreur de suppression',
      message: error || 'Impossible de retirer le participant. Veuillez réessayer.',
      type: 'error',
    }),
    created: (participantName: string) => show({
      title: 'Participant créé',
      message: `"${participantName}" a été ajouté avec succès.`,
      type: 'success',
    }),
    updated: (participantName: string) => show({
      title: 'Participant modifié',
      message: `Les informations de "${participantName}" ont été mises à jour.`,
      type: 'success',
    }),
    deleted: (participantName: string) => show({
      title: 'Participant supprimé',
      message: `"${participantName}" a été supprimé définitivement.`,
      type: 'info',
    }),
  },

  courses: {
    created: (courseName: string) => show({
      title: 'Formation créée',
      message: `La formation "${courseName}" a été créée avec succès.`,
      type: 'success',
    }),
    updated: (courseName: string) => show({
      title: 'Formation modifiée',
      message: `La formation "${courseName}" a été mise à jour.`,
      type: 'success',
    }),
    deleted: (courseName: string) => show({
      title: 'Formation supprimée',
      message: `La formation "${courseName}" a été supprimée.`,
      type: 'info',
    }),
    error: (action: string, error?: string) => show({
      title: `Erreur lors de ${action}`,
      message: error || 'Une erreur est survenue. Veuillez réessayer.',
      type: 'error',
    }),
  },

  sessions: {
    created: (courseName: string, date: string) => show({
      title: 'Session créée',
      message: `Session "${courseName}" programmée pour le ${date}.`,
      type: 'success',
    }),
    updated: (courseName: string) => show({
      title: 'Session modifiée',
      message: `La session "${courseName}" a été mise à jour.`,
      type: 'success',
    }),
    deleted: (courseName: string) => show({
      title: 'Session supprimée',
      message: `La session "${courseName}" a été supprimée.`,
      type: 'info',
    }),
    error: (action: string, error?: string) => show({
      title: `Erreur lors de ${action}`,
      message: error || 'Une erreur est survenue. Veuillez réessayer.',
      type: 'error',
    }),
  },

  system: {
    saveSuccess: (item: string) => show({
      title: 'Sauvegarde réussie',
      message: `${item} a été sauvegardé avec succès.`,
      type: 'success',
      autoClose: 3000,
    }),
    loadingError: (item: string) => show({
      title: 'Erreur de chargement',
      message: `Impossible de charger ${item}. Veuillez actualiser la page.`,
      type: 'error',
      autoClose: false,
    }),
    networkError: () => show({
      title: 'Erreur de connexion',
      message: 'Problème de connexion au serveur. Vérifiez votre connexion internet.',
      type: 'error',
      autoClose: false,
    }),
    permissionDenied: () => show({
      title: 'Accès refusé',
      message: 'Vous n\'avez pas les permissions nécessaires pour cette action.',
      type: 'warning',
    }),
    dataRefreshed: () => show({
      title: 'Données actualisées',
      message: 'Les informations ont été mises à jour.',
      type: 'info',
      autoClose: 2000,
    }),
  },

  bulk: {
    success: (action: string, count: number, item: string) => show({
      title: `${action} en lot réussie`,
      message: `${count} ${item}${count > 1 ? 's' : ''} ${action.toLowerCase()}${count > 1 ? 's' : ''}.`,
      type: 'success',
    }),
    partialSuccess: (successful: number, failed: number, action: string) => show({
      title: `${action} partiellement réussie`,
      message: `${successful} réussi${successful > 1 ? 's' : ''}, ${failed} échoué${failed > 1 ? 's' : ''}.`,
      type: 'warning',
    }),
    error: (action: string, error?: string) => show({
      title: `Erreur lors de ${action} en lot`,
      message: error || 'Une erreur est survenue lors de l\'opération en lot.',
      type: 'error',
    }),
  },
};