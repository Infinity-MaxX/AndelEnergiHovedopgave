const dataQualityErrors = [
    {
        Id: 1,
        RegistrationDate: '2026-11-01',
        ErrorSeverity: 1,
        CustomerEventId: null,
        ErrorType: 'Manglende kundenummer'
    },
    {
        Id: 2,
        RegistrationDate: '2026-11-10',
        ErrorSeverity: 2,
        CustomerEventId: 3,
        ErrorType: 'Forkert email'
    },
    {
        Id: 3,
        RegistrationDate: '2026-11-15',
        ErrorSeverity: 3,
        CustomerEventId: 2,
        ErrorType: 'Dublet kunde'
    },
    {
        Id: 4,
        RegistrationDate: '2026-10-20',
        ErrorSeverity: 1,
        CustomerEventId: null,
        ErrorType: 'Manglende telefonnummer'
    }
];

export default dataQualityErrors;