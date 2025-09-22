export const handleAuthError = (error: unknown): boolean => {
  if (error instanceof Error && error.message.includes('Authentication required')) {
    window.location.href = '/admin/login';
    return true;
  }
  return false;
};

export const withAuthErrorHandling = async <T>(
  apiCall: () => Promise<T>,
  onError?: (error: unknown) => void
): Promise<T | null> => {
  try {
    return await apiCall();
  } catch (error) {
    if (handleAuthError(error)) {
      return null;
    }

    if (onError) {
      onError(error);
    }

    throw error;
  }
};